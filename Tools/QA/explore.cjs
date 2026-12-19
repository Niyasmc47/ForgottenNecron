// Desktop QA against serve.py --explore. Uses ordinary keyboard and mouse input.
// Review results from the captured screens. Timings vary with drafts and hardware.
const fs=require('fs');
const player=require('./player.cjs');
const {beginSample}=require('./duel.cjs');
const film=process.argv.includes('--record');
const migrate=process.argv.includes('--migrate');
const role=Number(process.env.ROLE || 2);
const dir='Builds/Explore/'+(migrate?'Migration':film?'Movie':'Role'+role);
fs.mkdirSync(dir,{recursive:true});
const profile=fs.mkdtempSync('Builds/Explore/profile-');
if(migrate) {
    // Copy only a previous local QA fixture. Never use a personal Chrome profile.
    const from=process.env.QA_FIXTURE;
    if(!/^profile-[a-zA-Z0-9]+$/.test(from)) throw Error('Specify a Phase 3 QA fixture');
    const db='Default/IndexedDB/http_127.0.0.1_18474.indexeddb.leveldb';
    fs.cpSync('Builds/Run/'+from+'/'+db,profile+'/'+db,{recursive:true});
}
let p;
const wait=ms=>p.waitForTimeout(ms);
async function keys(...list) {
    for(const k of list) {
        await p.keyboard.press(String(k),{delay:70});
        await wait(160);
    }
}
async function hold(k,ms) {
    await p.keyboard.down(k);
    await wait(ms);
    await p.keyboard.up(k);
}
async function snap(name) {
    await wait(200);
    await p.screenshot({path:dir+'/'+name+'.png'});
    console.log(name);
}
async function verify() {
    p=await player.open(film,profile);
    await snap('Title');
    await p.mouse.click(640,420,{delay:80});
    await snap('Classes');
    await keys(role);
    await snap('Base');
    if(migrate) {
        await keys(2,4);
        await snap('Items');
        await keys(8,9);
        await snap('Audio');
        await keys(1,7,1,1);
        await snap('Tree');
        await keys(4,6,1,9);
        await snap('Helmet');
        await keys('Escape',8,4,7);
        await snap('Craft');
        await wait(1700);
        await p.reload();
        await p.click('#enter');
        await p.waitForSelector('#gate',{state:'hidden',timeout:60000});
        await wait(2200);
        await keys(1,role,7);
        await snap('ReloadTree');
        await keys(4,8);
        await snap('ReloadCraft');
        await keys(9,6);
        await snap('ReloadHelmet');
        await keys('Escape',1,2);
        await snap('Night');
        return;
    }
    await keys(1);
    await snap('Route');
    await keys(1);
    await snap('First');
    if(film) await player.start(p);
    const speed=[0,5.4,6.35,5.65,7.1,5.5,5][role];
    const samples=[];
    const melee=role===1||role===4;
    for(let i=0;i<5;i++) {
        if(!film) await snap('Room'+i);
        const stop=film?null:await beginSample(p);
        await p.keyboard.down('j');
        if(melee) await hold('d',700);
        await wait(220);
        await keys('f');
        if(film) await snap('Combat'+i);
        if(i===4) {
            await hold('d',700);
            await keys('Space');
            await wait(2400);
            await keys('e');
            await wait(2150);
            await keys('f');
        }
        await wait(i===4?6000:i===3?6700:4900);
        await p.keyboard.up('j');
        if(stop) samples.push(await stop());
        await snap('Clear'+i);
        if(i<4) await keys(1);
        if(film && i===0) {
            await hold('d',1270);
            await hold('w',3650);
            await snap('Treasure');
            await hold('s',3650);
            await snap('Backtrack');
        }
        const walk=film?null:await beginSample(p);
        await p.keyboard.down('d');
        const distance=i===0 && film?20:30;
        if(film) {
            await wait((distance-6)*1000/speed);
            await snap('Bridge'+i);
            await wait(1200);
        } else await wait(distance*1000/speed+350);
        await p.keyboard.up('d');
        if(walk) samples.push(await walk());
        if(film) await snap('Arrival'+i);
    }
    if(!film) {
        const result=samples;
        fs.writeFileSync(dir+'/timing.json',JSON.stringify(result,null,2));
        console.log(result[0].renderer,result.map(s=>s.draws.hz));
    }
    // A boss shove can leave the player just outside the four-metre exit.
    // Read the white minimap marker after profiling, then steer with normal inputs.
    const map=await p.screenshot({clip:{x:1185,y:126,width:65,height:34}});
    const offset=await p.evaluate(async png=>{
        const image=new Image();
        image.src='data:image/png;base64,'+png;
        await image.decode();
        const ctx=document.createElement('canvas').getContext('2d');
        ctx.drawImage(image,0,0);
        const pixels=ctx.getImageData(0,0,65,34).data;
        let total=0,count=0;
        for(let i=0;i<pixels.length;i+=4) {
            if(Math.min(pixels[i],pixels[i+1],pixels[i+2])<=248) continue;
            total+=Math.floor(i/260)+.5;
            count++;
        }
        return count===49?(total/count-17)/1.48:null;
    },map.toString('base64'));
    if(offset!==null) {
        if(Math.abs(offset)>1) await hold(offset<0?'s':'w',Math.abs(offset)*950/speed);
        await hold('d',3400);
    }
    await snap('Result');
    if(film) await player.finish(p,dir);
}
verify().catch(err=>{console.error(err);process.exitCode=1}).finally(async()=>{if(p)await p.context().close()});
