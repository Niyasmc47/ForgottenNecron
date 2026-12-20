const fs=require('fs');
const player=require('./player.cjs');
const dir='Builds/Depth/';
fs.mkdirSync(dir,{recursive:true});
(async()=>{
    const p=await player.open(false,fs.mkdtempSync(dir+'profile-'));
    try {
        await p.click('#expand');
        await p.waitForFunction(()=>document.fullscreenElement!==null);
        await p.click('#expand');
        await p.waitForFunction(()=>document.fullscreenElement===null);
        await p.waitForTimeout(500);
        for(const key of ['1','2']) {
            await p.keyboard.press(key,{delay:90});
            await p.waitForTimeout(450);
        }
        for(const [width,height] of [[1280,720],[1920,1080],[1366,768],[1440,900]]) {
            await p.setViewportSize({width,height});
            await p.waitForTimeout(1200);
            const box=await p.locator('canvas').boundingBox();
            console.log(width,height,box);
            if(Math.abs(box.width-box.height*16/9)>1||box.width>width+1||box.height>height+1||
                Math.min(width-box.width,height-box.height)>1) throw Error('Canvas does not fit');
            await p.screenshot({path:dir+'Base'+width+'.png'});
        }
    } finally {await p.context().close()}
})().catch(error=>{console.error(error);process.exitCode=1});
