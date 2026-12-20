// Foreground, sandboxed Chrome. Run against serve.py --depth in separate QA profiles.
const fs=require('fs');
const player=require('./player.cjs');
const {beginSample}=require('./duel.cjs');
const film=process.argv.includes('--record'), migrate=process.argv.includes('--migrate');
const role=Number(process.env.ROLE || 2);
const root='Builds/Depth/';
const dir=root+(migrate?'Migration':film?'Movie':'Role'+role);
fs.mkdirSync(dir,{recursive:true});
const profile=fs.mkdtempSync(root+'profile-');
if(migrate) {
    const from=process.env.QA_FIXTURE;
    if(!/^profile-[a-zA-Z0-9]+$/.test(from)) throw Error('Specify a Phase 4 QA fixture');
    const db='Default/IndexedDB/http_127.0.0.1_18474.indexeddb.leveldb';
    fs.cpSync('Builds/Explore/'+from+'/'+db,profile+'/'+db,{recursive:true});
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
async function menu() {
    await keys(2,4);
    await snap('Inventory');
    await p.mouse.click(189,149,{delay:80});
    await snap('Filter');
    await p.mouse.click(526,149,{delay:80});
    await snap('Sort');
    await keys(8,6);
    await snap('Equipment');
    await keys('Escape',8);
    await snap('Runes');
    await keys(9,7);
    await snap('Skills');
    await keys(4,4);
    await snap('Ability');
    await keys(2,3);
    await snap('Forge');
    await keys(1);
    await snap('Purchase');
    await keys(9);
    await snap('Settings');
    await p.mouse.click(250,590,{delay:90});
    await keys(1);
    await p.mouse.click(172,559,{delay:90});
    await snap('Records');
    await keys(1);
    await p.mouse.click(172,606,{delay:90});
    await snap('Relics');
    await keys(7,1,7);
    await snap('Hard');
    await player.finish(p,dir);
    await wait(1700);
    await p.reload();
    await p.click('#enter');
    await p.waitForSelector('#gate',{state:'hidden',timeout:60000});
    await wait(2200);
    await keys(1,role);
    await snap('ReloadBase');
    await keys(9);
    await snap('ReloadSettings');
    await keys(1,1);
    await snap('ReloadMode');
    await keys(2);
    await snap('Night');
    await p.keyboard.down('j');
    await keys('f');
    await wait(2100);
    await snap('NightFight');
    await p.keyboard.up('j');
}
// Read the minimap as pixels. The driver never touches campaign state.
async function map() {
    const data=await p.screenshot({clip:{x:998,y:82,width:252,height:112}});
    return p.evaluate(async png=>{
        const image=new Image();
        image.src='data:image/png;base64,'+png;
        await image.decode();
        const ctx=document.createElement('canvas').getContext('2d');
        ctx.drawImage(image,0,0);
        const pixels=ctx.getImageData(0,0,252,112).data;
        let x=0,y=0,count=0,wing=0,n=0;
        for(let i=0;i<pixels.length;i+=4) {
            const a=i/4%252+998.5,b=Math.floor(i/1008)+82.5;
            if(a>1019 && a<1029 && Math.abs(b-143)>19 && pixels[i]===148 && pixels[i+1]===64) {
                wing+=b;n++;
            }
            if(Math.min(pixels[i],pixels[i+1],pixels[i+2])<=248) continue;
            x+=a;y+=b;count++;
        }
        return {x:(x/count-1031)*30/47,y:(143-y/count)/1.48,wing:(143-wing/n)/1.48,count};
    },data.toString('base64'));
}
async function play() {
    await keys(1);
    await snap('Route');
    await keys(1);
    await snap('First');
    if(film) await player.start(p);
    const speed=[0,5.4,6.35,5.65,7.1,5.5,5][role];
    const samples=[];
    for(let i=0;i<5;i++) {
        await snap('Room'+i);
        const stop=film?null:await beginSample(p);
        await p.keyboard.down('j');
        await wait(210);
        await keys('f');
        if(film) await snap('Combat'+i);
        if(i===4) {
            await hold('d',570);
            await keys('Space');
            await wait(2400);
            await keys('e');
            await wait(2250);
            await keys('f');
        }
        await wait(i===4?6500:i===3?7000:5100);
        await p.keyboard.up('j');
        if(stop) samples.push(await stop());
        await snap('Clear'+i);
        if(i<4) await keys(1);
        let loc=await map();
        console.log('Location',loc);
        if(film && i===0 && Number.isFinite(loc.wing)) {
            await hold('d',Math.abs(loc.x)*960/speed);
            const center=await map();
            if(Math.abs(center.x)>.65 && Math.abs(center.x)<4)
                await hold(center.x>0?'a':'d',Math.abs(center.x)*930/speed);
            const north=loc.wing>0;
            await hold(north?'w':'s',Math.abs(loc.wing)*1010/speed);
            const there=await map();
            if(Math.abs(there.y-loc.wing)>1.15)
                await hold(there.y>loc.wing?'s':'w',Math.abs(there.y-loc.wing)*880/speed);
            await snap('Treasure');
            loc=await map();
            await hold(north?'s':'w',Math.abs(loc.y)*980/speed);
            await snap('Backtrack');
            loc=await map();
        }
        if(Math.abs(loc.y)>.9 && Math.abs(loc.y)<10) await hold(loc.y<0?'w':'s',Math.abs(loc.y)*920/speed);
        const distance=loc.count===49?Math.max(8,30*i+23-loc.x):31;
        const walk=film?null:await beginSample(p);
        await p.keyboard.down('d');
        if(film) {
            await wait(Math.max(1,distance-8)*1000/speed);
            await snap('Bridge'+i);
            await wait(1370);
        } else await wait(distance*1000/speed+350);
        await p.keyboard.up('d');
        if(walk) samples.push(await walk());
        if(i===4) {
            const end=await map();
            if(end.count===49) {
                if(Math.abs(end.y)>1) await hold(end.y<0?'w':'s',Math.abs(end.y)*950/speed);
                await hold('d',3200);
            }
        }
    }
    await snap('Result');
    if(film) await player.finish(p,dir);
    else fs.writeFileSync(dir+'/timing.json',JSON.stringify(samples,null,2));
}
async function verify() {
    const start=Date.now();
    p=await player.open(film||migrate,profile);
    cdp=await p.context().newCDPSession(p);
    const browser=p.context().browser();
    if(browser) browserSession=await browser.newBrowserCDPSession();
    console.log('Navigation ms including launch and 2300 ms settle',Date.now()-start);
    await snap('Title');
    if(migrate) await player.start(p);
    await keys(1);
    await snap('Classes');
    await keys(role);
    await snap('Base');
    if(migrate) await menu(); else await play();
    fs.writeFileSync(dir+'/memory.json',JSON.stringify(memory,null,2));
}
verify().catch(err=>{console.error(err);process.exitCode=1}).finally(async()=>{if(p) await p.context().close()});
