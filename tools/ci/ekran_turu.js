// Ekran turu: WebGL derlemesini basliksiz Chrome'da (yazilim WebGL) acar; oyun konsola "EKRAN_CEK|ad" yazdikca
// goruntu alir, tum konsolu konsol.txt'ye yazar. node ekran_turu.js <url> <klasor>
const { chromium } = require('playwright');
const fs = require('fs'), path = require('path');
(async () => {
  const [url, dir] = process.argv.slice(2);
  fs.mkdirSync(dir, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--enable-webgl'] });
  const page = await browser.newPage({ viewport: { width: 540, height: 1170 }, deviceScaleFactor: 2 });
  const log = fs.createWriteStream(path.join(dir, 'konsol.txt'));
  let done = false, n = 0, busy = Promise.resolve();
  page.on('dialog', d => d.dismiss().catch(() => {}));
  page.on('console', msg => {
    const t = msg.text(); log.write(t + '\n');
    const m = t.match(/EKRAN_CEK\|(\S+)/);
    if (m) { const f = path.join(dir, m[1] + '.jpg'); busy = busy.then(() => page.screenshot({ path: f, type: 'jpeg', quality: 85 })).then(() => n++).catch(e => log.write('HATA ' + e + '\n')); }
    if (t.includes('TASMA_BITTI')) done = true;
  });
  await page.goto(url, { waitUntil: 'load', timeout: 120000 });
  const t0 = Date.now();
  while (!done && Date.now() - t0 < 35 * 60 * 1000) {
    await new Promise(r => setTimeout(r, 5000));
    if (n === 0 && Date.now() - t0 > 90000 && Date.now() - t0 < 96000) await page.screenshot({ path: path.join(dir, '_baslangic.jpg'), type: 'jpeg' });
  }
  await busy; log.end(); await browser.close();
  console.log('goruntu', n, 'bitti', done);
})();
