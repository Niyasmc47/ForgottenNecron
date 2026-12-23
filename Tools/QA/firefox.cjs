// Node 22+, system Firefox BiDi on loopback with a disposable browser profile.
const fs=require('fs'),child=require('child_process');
const out='Builds/Circuit/';
const profile=fs.mkdtempSync(out+'firefox-');
fs.writeFileSync(profile+'/user.js',[
    'user_pref("datareporting.healthreport.uploadEnabled", false);',
    'user_pref("toolkit.telemetry.enabled", false);',
    'user_pref("browser.shell.checkDefaultBrowser", false);',
    'user_pref("browser.startup.homepage", "about:blank");'
].join('\n'));
const firefox=child.spawn('/usr/bin/firefox',['--no-remote','--profile',fs.realpathSync(profile),'--remote-debugging-port','18792','about:blank'],{stdio:'inherit'});
const wait=ms=>new Promise(resolve=>setTimeout(resolve,ms));
let id=0,socket;
const pending=new Map();
function send(method,params={}) {
    return new Promise((resolve,reject)=>{
        pending.set(++id,{resolve,reject});
        socket.send(JSON.stringify({id,method,params}));
    });
}
async function verify() {
    await wait(4500);
    socket=new WebSocket('ws://127.0.0.1:18792/session');
    await new Promise((resolve,reject)=>{socket.onopen=resolve;socket.onerror=()=>reject(Error('Firefox connection'));});
    socket.onmessage=({data})=>{
        const msg=JSON.parse(data);
        if(msg.type==='event') {
            if(msg.params.level==='error') console.error(msg.params.text);
            return;
        }
        const cb=pending.get(msg.id);pending.delete(msg.id);
        if(msg.error) cb.reject(Error(msg.message));else cb.resolve(msg.result);
    };
    const session=await send('session.new',{capabilities:{}});
    console.log('Firefox',session.capabilities.browserVersion);
    await send('session.subscribe',{events:['log.entryAdded']});
    const {context}=(await send('browsingContext.getTree')).contexts[0];
    const read=async expression=>(await send('script.evaluate',{expression,target:{context},awaitPromise:true})).result?.value;
    // Gecko viewport snapshots omit the WebGL surface on some compositors.
    // Read the game's own canvas before the drawing buffer is discarded.
    const snap=async name=>{
        const data=await read(`new Promise(resolve=>{
            const canvas=document.querySelector('#game');
            let n=0;
            function frame(){
                const url=canvas.toDataURL();
                if(++n<8 && url.length<60000) requestAnimationFrame(frame);
                else resolve(url);
            }
            requestAnimationFrame(frame);
        })`);
        console.log(name,data.length);
        fs.writeFileSync(out+'Firefox'+name+'.png',Buffer.from(data.split(',')[1],'base64'));
    };
    const keys=actions=>send('input.performActions',{context,actions:[{type:'key',id:'keys',actions}]});
    const key=value=>keys([{type:'keyDown',value},{type:'pause',duration:125},{type:'keyUp',value},{type:'pause',duration:350}]);
    await send('browsingContext.navigate',{context,url:'http://127.0.0.1:18474/',wait:'complete'});
    await send('browsingContext.activate',{context});
    await wait(650);
    const x=await read("Math.round(document.querySelector('#enter').getBoundingClientRect().x+40)");
    const y=await read("Math.round(document.querySelector('#enter').getBoundingClientRect().y+15)");
    console.log('Enter button',x,y);
    await send('input.performActions',{context,actions:[{type:'pointer',id:'mouse',actions:[
        {type:'pointerMove',x,y},{type:'pointerDown',button:0},{type:'pause',duration:140},{type:'pointerUp',button:0}
    ]}]});
    for(let i=0;i<60;i++) {
        if(await read("document.querySelector('#gate').hidden")) break;
        await wait(700);
    }
    await wait(3100);await snap('Title');
    console.log(await read("document.querySelector('#gate').hidden+' '+document.activeElement.id"));
    for(const k of ['1','6','1','1','f']) await key(k);
    await keys([{type:'keyDown',value:'j'}]);
    await wait(1050);await snap('Combat');
    await keys([{type:'keyUp',value:'j'}]);await key('p');await snap('Pause');
    await send('browser.close');await wait(1100);
}
const timeout=setTimeout(()=>{firefox.kill();process.exit(1);},85000);
verify().catch(e=>{console.error(e);process.exitCode=1;}).finally(()=>{clearTimeout(timeout); socket?.close();firefox.kill();});
