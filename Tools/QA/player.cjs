// Sandboxed local Chrome and optional canvas / game audio capture.
const fs=require('fs');
const {chromium}=require(process.env.PLAYWRIGHT_PATH || 'playwright');


async function open(recording,profile) {
    const context = await chromium.launchPersistentContext(profile, {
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
    await page.goto('http://127.0.0.1:18474/');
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

async function finish(page,folder) {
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

module.exports={open,start,finish};
