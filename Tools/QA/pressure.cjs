// Reopen a copy of the Phase 6 Hard QA result and measure a separate Night Vault fight.
const fs=require('fs');
const player=require('./player.cjs');
const {beginSample}=require('./duel.cjs');
const root='Builds/Circuit/',fixture=process.env.QA_FIXTURE;
if(!/^profile-[a-zA-Z0-9]+$/.test(fixture)) throw Error('Specify the isolated Hard QA fixture');
const storage='/Default/IndexedDB/http_127.0.0.1_18474.indexeddb.leveldb';
const temp=fs.mkdtempSync(root+'profile-');
fs.cpSync(root+fixture+storage,temp+storage,{recursive:true});
let p;
async function run() {
    p=await player.open(false,temp);
    const wait=ms=>p.waitForTimeout(ms);
    const key=async k=>{await p.keyboard.press(k,{delay:90});await wait(340);};
    const snap=name=>p.screenshot({path:root+name+'.png'});
    await key('1');await key('2');
    await p.mouse.click(171,559,{delay:90});await wait(350);
    await key('2');await snap('Personal');
    await key('1');await key('1');await key('1');await snap('Floor');
    await key('2');await wait(550);await snap('Night');
    const end=await beginSample(p);
    // Time a sparse sample of indexed draws. GPU queries never block frame submission.
    const supported=await p.evaluate(()=>{
        const gl=document.querySelector('canvas').getContext('webgl2');
        const ext=gl.getExtension('EXT_disjoint_timer_query_webgl2');
        if(!ext) return false;
        const draw=gl.drawElements,queries=[];
        let count=0;
        gl.drawElements=function(...args) {
            if(++count%301 || queries.length>=128) return draw.apply(this,args);
            const q=gl.createQuery();
            gl.beginQuery(ext.TIME_ELAPSED_EXT,q);
            const r=draw.apply(this,args);
            gl.endQuery(ext.TIME_ELAPSED_EXT); queries.push(q);
            return r;
        };
        window.finishQueries=()=>{
            gl.drawElements=draw;
            const finished=queries.filter(q=>gl.getQueryParameter(q,gl.QUERY_RESULT_AVAILABLE));
            const values=gl.getParameter(ext.GPU_DISJOINT_EXT)?[]:finished.map(q=>gl.getQueryParameter(q,gl.QUERY_RESULT)/1e6);
            for(const q of queries) gl.deleteQuery(q);
            return values;
        };
        return true;
    });
    await p.keyboard.down('j');await key('f');await wait(2580);await key('e');await wait(2350);await key('f');
    await p.keyboard.up('j');
    const gpu=supported?await p.evaluate(()=>window.finishQueries()):null;
    const intervals=await end();
    console.log('Timer available',supported,'indexed samples',gpu?.length,intervals);
    fs.writeFileSync(root+'pressure.json',JSON.stringify({gpu,intervals},null,2));
    await snap('NightResult');
}
run().catch(e=>{console.error(e);process.exitCode=1;}).finally(async()=>{if(p) await p.context().close();});
