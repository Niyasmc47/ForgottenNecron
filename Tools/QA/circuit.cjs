// Foreground, sandboxed Chrome. Run against serve.py --circuit in separate QA profiles.
const fs=require('fs');
const player=require('./player.cjs');
const {beginSample}=require('./duel.cjs');
const film=process.argv.includes('--record'), migrate=process.argv.includes('--migrate');
const role=Number(process.env.ROLE || 2);
const root='Builds/Circuit/';
const daily=process.argv.includes('--daily');
const dir=root+(daily?'Daily':process.argv.includes('--menu')?'Menu':migrate?'Hard':film?'Movie':'Role'+role);
fs.mkdirSync(dir,{recursive:true});
const profile=fs.mkdtempSync(root+'profile-');
if(migrate) {
    const from=process.env.QA_FIXTURE;
    if(!/^profile-[a-zA-Z0-9]+$/.test(from)) throw Error('Specify a Phase 5 QA fixture');
    const db='Default/IndexedDB/http_127.0.0.1_18474.indexeddb.leveldb';
    fs.cpSync('Builds/Depth/'+from+'/'+db,profile+'/'+db,{recursive:true});
}
let p,cdp,browserSession;
async function rendererRSS() {
    if(!browserSession || process.platform!=='linux') return null;
    const info=await browserSession.send('SystemInfo.getProcessInfo');
    let kb=0;
    for(const proc of info.processInfo) {
        if(proc.type!=='renderer') continue;
        try {
            const status=fs.readFileSync('/proc/'+proc.id+'/status','utf8');
            kb+=Number(status.match(/^VmRSS:\s+(\d+)/m)?.[1]||0);
        } catch(error) {
            if(error.code!=='ENOENT') throw error;
        }
    }
    return kb||null;
}
const memory=[];
const wait=ms=>p.waitForTimeout(ms);
async function keys(...list) {
    for(const k of list) {
        await p.keyboard.press(String(k),{delay:85});
        await wait(220);
    }
}
async function hold(k,ms) {
    await p.keyboard.down(k);
    await wait(ms);
    await p.keyboard.up(k);
}
async function snap(name) {
    await wait(220);
    memory.push({name,rendererKiB:await rendererRSS(),...await cdp.send('Runtime.getHeapUsage')});
    await p.screenshot({path:dir+'/'+name+'.png'});
    console.log(name);
}
async function click(x,y) {
    await p.mouse.click(x,y,{delay:90});
    await wait(370);
}
async function menu() {
    if(film) await player.start(p);
    await keys(9); await snap('Settings');
    await click(1018,590); await snap('Display');
    await keys(2); await snap('Bindings');
    await keys(2,'k'); await snap('Bound');
    await keys('Escape','Escape','Escape');
    await click(173,134); await keys(3); await snap('Camp'); await keys(1);
    await keys(2); await snap('Inventory');
    await click(1005,590); await keys('r','i','m','e','Enter'); await snap('Search');
    await keys(8);
    await click(171,559); await snap('Records');
    await keys(2); await snap('Daily'); await keys(1,3);
    await snap('Medals'); await keys(3); await snap('Collection');
    await keys(4); await snap('Powers'); await keys(5); await snap('Bestiary');
    await keys(1,1);
    if(film) await player.finish(p,dir);
    for(const [width,height] of [[1366,768],[1920,1080],[1280,720]]) {
        await p.setViewportSize({width,height});await wait(400);await snap('Base'+width);
    }
    await p.click('#expand');await wait(500);
    console.log('Fullscreen, focus',await p.evaluate(()=>[!!document.fullscreenElement,document.activeElement.id]));
    await snap('Full');
    await p.click('#expand');
    await wait(1300); await p.reload(); await p.click('#enter');
    await p.waitForSelector('#gate',{state:'hidden',timeout:60000});await wait(1800);
    await keys(1,role);await snap('Reload');
    await p.context().close();
    p=await player.open(false,profile);cdp=await p.context().newCDPSession(p);browserSession=null;
    await keys(1,role); await snap('Reopen');
    await keys(9);await click(1018,590);await keys(2);await snap('SavedKey');
    await keys('Escape','Escape','Escape');await click(173,134);await snap('SavedSet');
}
let north,turn;
// Locate the white player square and newly revealed route, entirely from rendered pixels.
async function locate() {
    const data=await p.screenshot({clip:{x:999,y:78,width:252,height:132}});
    const m=await p.evaluate(async png=>{
        const img=new Image();img.src='data:image/png;base64,'+png;await img.decode();
        const ctx=document.createElement('canvas').getContext('2d');ctx.drawImage(img,0,0);
        const data=ctx.getImageData(0,0,252,132).data;
        let x=0,y=0,n=0;const red=[],gold=[];
        for(let i=0;i<data.length;i+=4) {
            const a=i/4%252+999.5,b=Math.floor(i/1008)+78.5;
            if(Math.min(data[i],data[i+1],data[i+2])>248) { x+=a;y+=b;n++; }
            if(data[i]===148 && data[i+1]===64) red.push([a,b]);
            if(Math.abs(data[i]-191)<2 && Math.abs(data[i+1]-140)<2) gold.push([a,b]);
        }
        return {x:x/n,y:y/n,n,red,gold};
    },data.toString('base64'));
    if(m.n!==49) throw Error('Exploration marker size '+m.n);
    north??=m.y>145?1:-1;
    const world=([x,y])=>[36+(x-1125)/1.23,19*north+(145-y)/.89];
    const [x,y]=world([m.x,m.y]);
    const red=m.red.map(world).filter(([u,v])=>Math.abs(v-36*north)<8 && Math.abs(u-36)>20);
    if(red.length>40) turn=red[0][0]>36?1:-1;
    const gold=m.gold.map(world).filter(([u,v])=>Math.abs(v-72*north)<3);
    return {x,y,exit:gold.length?Math.sign(gold[0][0]-36-36*turn):0};
}
async function play() {
    if(daily) {
        await click(171,559);await keys(2);await snap('Rules');await keys(3);
    } else {
        await keys(1);await snap('Floors');await keys(Number(process.env.FLOOR || 1));
    }
    if(migrate) await keys('Tab');
    if(film) await player.start(p);
    const speed=[0,5.4,6.35,5.65,7.1,5.5,5][role],samples=[];
    try {
        for(let i=0;i<5;i++) {
            await snap('Room'+i);
            const stop=film?null:await beginSample(p);
            await p.keyboard.down('j');await keys('f');
            if(film) await snap('Group'+i);
            if(i===4) { await hold('d',500); await keys('Space'); }
            await wait(2550);await keys('e');await wait(2470);await keys('f');
            if(i>=2) { await wait(3000);await keys('e');await wait(2100);await keys('f'); }
            if(i===4) await wait(3500);
            await p.keyboard.up('j');
            if(stop) samples.push(await stop());
            await snap('Draft'+i);
            if(i<4) await keys(1);
            await snap('Map'+i);
            let loc=await locate();
            const dx=[1,0,turn,0,loc.exit][i],dy=i%2?north:0;
            if(!dx && !dy) throw Error('Unknown turn');
            const cx=[0,36,36,36+36*turn,36+36*turn][i],cy=[0,0,north*36,north*36,north*72][i];
            console.log(i,loc,dx,dy,cx,cy);
            for(let attempt=0;attempt<5;attempt++) {
                const offset=dx?cy-loc.y:cx-loc.x;
                if(Math.abs(offset)<.85) break;
                await hold(dx?offset>0?'w':'s':offset>0?'d':'a',Math.abs(offset)*930/speed);
                await wait(100);loc=await locate();
            }
            const key=dx?dx>0?'d':'a':dy>0?'w':'s';
            const walk=film?null:await beginSample(p);
            await p.keyboard.down(key);
            const distance=(i===4?23:26)+(cx-loc.x)*dx+(cy-loc.y)*dy;
            await wait(Math.max(300,(distance-7)*1000/speed));
            if(film) await snap('Bridge'+i);
            await wait(1460);await p.keyboard.up(key);
            if(walk) samples.push(await walk());
        }
        await snap('Result');
        if(daily) {
            await keys(1);await click(171,559);await keys(2);await snap('NewTime');
            await keys(1,3);await snap('Earned');await keys(5);await snap('Sightings');
        }
    } finally {
        await snap('Final');
        if(film) await player.finish(p,dir);
        fs.writeFileSync(dir+'/timing.json',JSON.stringify(samples,null,2));
    }
}
async function verify() {
    const start=Date.now();
    p=await player.open(film,profile);
    cdp=await p.context().newCDPSession(p);
    const browser=p.context().browser();
    if(browser) browserSession=await browser.newBrowserCDPSession();
    console.log('Navigation ms including launch and 2300 ms settle',Date.now()-start);
    await snap('Title');
    await keys(1);
    await snap('Classes');
    await keys(role);
    await snap('Base');
    if(process.argv.includes('--menu')) await menu(); else await play();
    fs.writeFileSync(dir+'/memory.json',JSON.stringify(memory,null,2));
}
verify().catch(err=>{console.error(err);process.exitCode=1}).finally(async()=>{if(p) await p.context().close()});
