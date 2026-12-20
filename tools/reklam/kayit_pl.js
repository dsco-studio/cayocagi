// Oynanabilir reklami sanal saatle kare kare kaydeder (30 fps). node kayit_pl.js <html> <klasor> <lvl> <sure_sn>
const { chromium } = require('playwright'); const fs = require('fs'), path = require('path');
(async () => {
  const [file, dir, lvl, dur] = process.argv.slice(2); fs.mkdirSync(dir, { recursive: true });
  const b = await chromium.launch({ executablePath: '/usr/bin/google-chrome' });
  const p = await b.newPage({ viewport: { width: 540, height: 960 }, deviceScaleFactor: 2 });
  await p.addInitScript(() => {
    window.__q = []; window.__vt = 0; window.__tm = [];
    window.requestAnimationFrame = cb => { window.__q.push(cb); return 1; };
    window.setTimeout = (fn, ms) => { window.__tm.push({ at: window.__vt + (ms || 0), fn }); return 1; };
    window.__step = () => { window.__vt += 1000 / 30; const due = window.__tm.filter(t => t.at <= window.__vt); window.__tm = window.__tm.filter(t => t.at > window.__vt);
      due.forEach(t => t.fn()); const q = window.__q; window.__q = []; q.forEach(cb => cb(window.__vt)); };
  });
  const ses = []; let curF = 0; p.on('console', m => { const k = m.text().match(/VSES\|(\S+)\|([\d.]+)\|([\d.]+)/); if (k) ses.push(curF + ' ' + k[1] + ' ' + k[2] + ' ' + k[3]); });
  await p.goto('file://' + file + '?video=1&lvl=' + lvl); await p.waitForTimeout(800);
  for (let i = 0; i < 40; i++) await p.evaluate(() => window.__step());   // isinma (font, tablolar)
  // tiklama plani
  const n = lvl === '1' ? 5 : 3;
  const pos = i => { const per = n <= 3 ? n : Math.ceil(n / 2), gap = Math.min(150, 500 / per), rows = Math.ceil(n / per);
    const r = Math.floor(i / per), c = i % per, inRow = Math.min(per, n - r * per); return [270 + (c - (inRow - 1) / 2) * gap, rows === 1 ? 560 : 395 + r * 255]; };
  const plan = lvl === '1' ? [[2,3],[0,2],[0,3],[2,0],[1,2],[1,3],[1,2]] : [[0,2],[1,0],[1,2]];
  // totalT her adimda 1/30 artar; el basma fazi: (t*1.4)%1 in [0.55,0.8] -> t = (k+0.6)/1.4
  const t0 = await p.evaluate(() => 0);
  let taps = [], t = 2.9;
  const nextPress = after => { let k = Math.ceil(after * 1.4 - 0.62); return (k + 0.62) / 1.4; };
  for (const [a, c] of plan) { t = nextPress(t); taps.push([t, a]); t = nextPress(t + 0.2); taps.push([t, c]); t += 1.15; }
  const frames = Math.round(+dur * 30); let ti = 0;
  for (let f = 0; f < frames; f++) {
    const now = (f + 40) / 30;
    while (ti < taps.length && taps[ti][0] <= now) { const [x, y] = pos(taps[ti][1]); await p.mouse.click(x, y); ti++; }
    curF = f;
    const data = await p.evaluate(() => { window.__step(); return document.getElementById('c').toDataURL('image/jpeg', 0.92); });
    fs.writeFileSync(path.join(dir, String(f).padStart(5, '0') + '.jpg'), Buffer.from(data.split(',')[1], 'base64'));
  }
  fs.writeFileSync(path.join(dir, 'tiklar.txt'), taps.map(x => (Math.round(x[0] * 30) - 40) + ' ' + x[1]).join('\n'));
  fs.writeFileSync(path.join(dir, 'sesler.txt'), ses.join('\n') + '\n');
  await b.close(); console.log('tamam', frames, 'son tik', taps[taps.length - 1][0].toFixed(2));
})();
