// Run from the project root against serve.py --run. Inspect the output stills for
// actual gates and balances. Input delivery by itself does not prove a clear.
const fs = require('fs');
const { chromium } = require(process.env.PLAYWRIGHT_PATH || 'playwright');
const { beginSample } = require('./duel.cjs');
fs.mkdirSync("Builds/Run",{recursive:true});
const profile = fs.mkdtempSync('Builds/Run/profile-');
const url = 'http://127.0.0.1:18474/';
const film = process.argv.includes('--record');
const folder = film ? 'Builds/Run' : 'Builds/Run/Sample';
fs.mkdirSync(folder, {recursive:true});
let context;

async function open(recording) {
    context = await chromium.launchPersistentContext(profile, {
        executablePath:process.env.CHROME_PATH || '/opt/google/chrome/chrome',
        headless:false, chromiumSandbox:true, viewport:{width:1280,height:720}
    });
    const page = context.pages()[0];
    page.on('pageerror', error => console.error(error.message));
    page.on('console', msg => {
        if (['warning','error'].includes(msg.type()) || /exception/i.test(msg.text()))
            console.log(msg.type(), msg.text().slice(0,300));
    });
    if (recording) await page.addInitScript(() => {
        // Route only the game output to the recording. No microphone.
        if (location.origin !== 'http://127.0.0.1:18474') return;
        const Native=window.AudioContext;
        window.AudioContext=class extends Native {
            constructor(...args) {
                super(...args);
                window.mix=this.createMediaStreamDestination();
            }
        };
        const original = AudioNode.prototype.connect;
        AudioNode.prototype.connect = function(target,...args) {
            const result = original.call(this,target,...args);
            if (target===this.context.destination && this.context instanceof AudioContext) {
                window.mix ??= this.context.createMediaStreamDestination();
                original.call(this,window.mix,...args);
            }
            return result;
        };
    });
    await page.goto(url);
    await page.click('#enter');
    await page.waitForSelector('#gate',{state:'hidden',timeout:60000});
    await page.waitForTimeout(2300);
    return page;
}

async function start(page) {
    await page.evaluate(() => {
        const stream=document.querySelector('canvas').captureStream(30);
        if (!window.mix) throw Error('No game audio context');
        stream.addTrack(window.mix.stream.getAudioTracks()[0]);
        window.chunks=[];
        window.rec=new MediaRecorder(stream,{mimeType:'video/webm;codecs=vp9,opus',videoBitsPerSecond:5200000});
        window.rec.ondataavailable=e=>window.chunks.push(e.data);
        window.rec.start();
    });
}

async function finish(page) {
    const data=await page.evaluate(()=>new Promise(resolve=>{
        window.rec.onstop=()=>{
            const reader=new FileReader();
            reader.onload=()=>resolve(reader.result.split(',')[1]);
            reader.readAsDataURL(new Blob(window.chunks));
        };
        window.rec.stop();
    }));
    fs.writeFileSync(folder+'/Dungeon.webm',Buffer.from(data,'base64'));
}

async function play() {
    let p=await open(film);
    const wait=ms=>p.waitForTimeout(ms);
    const snap=async name=>{
        await wait(240);
        await p.screenshot({path:folder+'/'+name+'.png'});
        console.log(name);
    };
    const tap=async (...keys)=>{
        for(const key of keys) {
            await p.keyboard.press(String(key),{delay:75});
            await wait(145);
        }
    };
    if(process.argv.includes('--pace')) {
        // Repeat three rooms and retreat on room four. No recording or
        // screenshots while sampling. Include menus, upgrades to class XP and saves.
        await tap(1,2);
        const stop=await beginSample(p);
        for(let i=0;i<5;i++) {
            await tap(1);
            for(let room=0;room<3;room++) {
                await p.keyboard.down('j');
                await wait(300);
                await tap('f');
                await wait(room===2?4230:3380);
                await p.keyboard.up('j');
                await tap(1);
            }
            await tap('p',2,1);
        }
        const result=await stop();
        console.log(result);
        fs.writeFileSync(folder+'/Pace.json',JSON.stringify(result,null,2));
        await snap('PaceEnd');
        return;
    }
    if(film) await start(p);
    await snap('Start');
    await p.mouse.click(640,425,{delay:80});
    await snap('Classes');
    await tap(2);
    await snap('Lodge');
    await tap(2,7);
    await snap('Unequipped');
    await tap(7,8,1);
    await snap('Ready');
    await tap('p',4,5);
    await snap('Pause');
    await tap('p');
    for(let room=1;room<=5;room++) {
        const end=!film && room===3 ? await beginSample(p) : null;
        await p.keyboard.down('j');
        await wait(280);
        await tap('f');
        if(!end) await snap('Duel'+room);
        if(room===5) {
            await p.keyboard.down('a');
            await wait(470);
            await p.keyboard.up('a');
            await wait(2340);
            await snap('Fury');
            await tap('Space');
            await wait(1470);
            await tap('f');
        }
        await wait(room===3?3900:room===4?5150:room===5?4400:2900);
        await p.keyboard.up('j');
        if(end) {
            const result=await end();
            console.log(result);
            fs.writeFileSync(folder+'/Mixed.json',JSON.stringify(result,null,2));
        }
        await snap(room===5?'Victory':'Draft'+room);
        await tap(1);
    }
    await snap('Bank');
    await tap(3);
    await snap('Weapon');
    await tap(1,4);
    await snap('Skill');
    await tap(1);
    await snap('Improved');
    await tap(2,5,7);
    await snap('Equipped');
    await tap(8,1);
    await snap('Repeat');
    if(film) await finish(p);
    await wait(1600);
    await context.close();
    p=await open(false);
    await snap('Reopen');
    await tap(1,2);
    await snap('Restored');
    await tap(2,4);
    await snap('Mastery');
    await p.reload();
    await p.click('#enter');
    await p.waitForSelector('#gate',{state:'hidden',timeout:60000});
    await wait(2300);
    await tap(1,2);
    await snap('Reload');
    await tap(2);
    await tap(8);
    for(const role of [1,3]) {
        await tap(5,role,1);
        await p.keyboard.down('j');
        await wait(700);
        await tap('f');
        await snap('Role'+role);
        await p.keyboard.up('j');
        await tap('p');
        await snap('Settings'+role);
        await tap(2,1);
    }
    await snap('Returns');
    if(!film) {
        await tap(1,'w');
        await wait(13400);
        await snap('Defeat');
        await tap(1);
        await snap('AfterLoss');
    }
}
play().catch(e=>{console.error(e);process.exitCode=1}).finally(async()=>{if(context)await context.close()});
