// Tanitim videosu kaydi: WebGL'i basliksiz Chrome'da acar, requestAnimationFrame'i ele alir ve oyunu kare kare
// ilerletir (oyun ?video=1 ile Time.captureFramerate=30 kullanir). Her kare JPEG olarak kaydedilir; oyunun
// "VSES|ad|ses|perde" satirlari kare numarasiyla sesler.txt'ye yazilir (ses sonradan ffmpeg/python ile karistirilir).
// node video_kayit.js <url> <klasor> <genislik> <yukseklik>   (CSS piksel; deviceScaleFactor 2)
const { chromium } = require('playwright');
const fs = require('fs'), path = require('path');
(async () => {
  const [url, dir, w, h] = process.argv.slice(2);
  fs.mkdirSync(dir, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--enable-webgl'] });
  const page = await browser.newPage({ viewport: { width: +w, height: +h }, deviceScaleFactor: 2 });
  await page.addInitScript(() => {
    window.__q = []; window.__vt = 0;
    window.requestAnimationFrame = cb => { window.__q.push(cb); return window.__q.length; };
    window.cancelAnimationFrame = () => {};
    window.__step = () => { const q = window.__q; window.__q = []; window.__vt += 1000 / 30; for (const cb of q) cb(window.__vt); return q.length; };
  });
  const log = fs.createWriteStream(path.join(dir, 'konsol.txt'));
  const ses = fs.createWriteStream(path.join(dir, 'sesler.txt'));
  let started = false, done = false, frame = 0;
  page.on('dialog', d => d.dismiss().catch(() => {}));
  page.on('console', msg => {
    const t = msg.text(); log.write(t + '\n');
    if (t.includes('VIDEO_BASLA')) started = true;
    if (t.includes('VIDEO_BITTI')) done = true;
    const m = t.match(/VSES\|(\S+)\|([\d.]+)\|([\d.]+)/);
    if (m && started) ses.write(frame + ' ' + m[1] + ' ' + m[2] + ' ' + m[3] + '\n');
    const k = t.match(/VSAHNE\|(\S+)/);
    if (k && started) ses.write(frame + ' #' + k[1] + '\n');
  });
  await page.goto(url, { waitUntil: 'load', timeout: 120000 });
  // yukleme + acilis: kayit yok, kareleri hizla ilerlet
  const t0 = Date.now();
  while (!started && Date.now() - t0 < 15 * 60 * 1000) {
    await page.evaluate(() => window.__step());
    await new Promise(r => setTimeout(r, 15));
  }
  console.log('basladi', started, Math.round((Date.now() - t0) / 1000), 'sn');
  // kayit: her adimda bir kare
  while (!done && frame < 90 * 30) {
    const data = await page.evaluate(() => {
      window.__step();
      const c = document.querySelector('#unity-canvas');
      return c.toDataURL('image/jpeg', 0.92);
    });
    fs.writeFileSync(path.join(dir, String(frame).padStart(5, '0') + '.jpg'), Buffer.from(data.split(',')[1], 'base64'));
    frame++;
    if (frame % 150 === 0) console.log('kare', frame);
  }
  ses.end(); log.end(); await browser.close();
  console.log('kare', frame, 'bitti', done);
})();
