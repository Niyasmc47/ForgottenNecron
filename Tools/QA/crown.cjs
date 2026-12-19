// Run from the project root against serve.py --run. Inspect the output stills for
// actual gates and balances. Input delivery by itself does not prove a clear.
const fs = require('fs');
const { beginSample } = require('./duel.cjs');
fs.mkdirSync("Builds/Run",{recursive:true});
const profile = fs.mkdtempSync('Builds/Run/profile-');
const film = process.argv.includes('--record');
const folder = film ? 'Builds/Run' : 'Builds/Run/Sample';
fs.mkdirSync(folder, {recursive:true});
const player=require('./player.cjs');
const {start}=player;
let context;
async function open(recording) {
    const page=await player.open(recording,profile);
    context=page.context();
    return page;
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
    if(film) await player.finish(p,folder);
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
