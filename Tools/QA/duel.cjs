// Playwright function. Run on a fresh, warmed Vault with auto off. No screenshots during sampling.
// The browser schedules callbacks independently from Unity. Count one WebGL draw-bearing
// interval at most per callback. This is a CPU submission proxy, not a GPU timer.
async function beginSample(page) {
    if (new URL(page.url()).origin !== 'http://127.0.0.1:18474') throw Error('Local Vault expected');
    await page.locator('canvas').focus();
    await page.evaluate(() => {
        const canvas = document.querySelector('canvas');
        const gl = canvas.getContext('webgl2');
        const debug = gl.getExtension('WEBGL_debug_renderer_info');
        let drew = false;
        const originals = new Map();
        for (const name of ['drawElements','drawArrays','drawElementsInstanced','drawArraysInstanced']) {
            const original = gl[name];
            originals.set(name, original);
            gl[name] = function(...args) {
                drew = true;
                return original.apply(this,args);
            };
        }
        let last, lastDraw, raf;
        const callbacks = [], draws = [];
        function frame(t) {
            if (last !== undefined) callbacks.push(t-last);
            last=t;
            if (drew) {
                if (lastDraw !== undefined) draws.push(t-lastDraw);
                lastDraw=t;
                drew=false;
            }
            raf=requestAnimationFrame(frame);
        }
        raf=requestAnimationFrame(frame);
        window.endDuelSample=()=>{
            cancelAnimationFrame(raf);
            for (const [name, original] of originals) gl[name]=original;
            delete window.endDuelSample;
            function summarize(values) {
                values.sort((a,b)=>a-b);
                const n=values.length, ms=values.reduce((x,y)=>x+y,0);
                const quantile=q=>Number(values[Math.ceil(q*n)-1]?.toFixed(2));
                return {n,ms:Math.round(ms),hz:Number((1000*n/ms).toFixed(2)),
                    p50:quantile(.5),p95:quantile(.95),p99:quantile(.99),max:quantile(1),
                    over50:values.filter(x=>x>50).length};
            }
            return {width:canvas.width,height:canvas.height,
                renderer:debug?gl.getParameter(debug.UNMASKED_RENDERER_WEBGL):gl.getParameter(gl.RENDERER),
                callbacks:summarize(callbacks),draws:summarize(draws)};
        };
    });
    return () => page.evaluate(()=>window.endDuelSample());
}

async function measureDuel(page) {
    const end=await beginSample(page);
    const tap = key => page.keyboard.press(key,{delay:80});
    const wait = t => page.waitForTimeout(t);
    const start=Date.now();
    let rounds=0;
    try {
        while (Date.now()-start<60000) {
            await tap('r');
            await page.keyboard.down('j');
            await wait(1650);
            if (rounds%3===0) await tap('e');
            else if (rounds%3===1) {
                await page.keyboard.down('s');
                await tap('Space');
                await page.keyboard.up('s');
            }
            await wait(1420);
            const side=rounds%2===0?'a':'d';
            await page.keyboard.down(side);
            await wait(360);
            await page.keyboard.up(side);
            await wait(930);
            await page.keyboard.up('j');
            rounds++;
        }
    } finally {
        for (const key of ['a','d','j','s']) await page.keyboard.up(key);
    }
    return {rounds,...await end()};
}
module.exports=measureDuel;
module.exports.beginSample=beginSample;
