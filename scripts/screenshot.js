const puppeteer = require('puppeteer');
const fs = require('fs');

(async () => {
  const pages = [
    'previews/dashboard.html',
    'previews/books.html',
    'previews/publications.html',
    'previews/borrow.html',
    'previews/students.html',
    'previews/librarians.html',
    'previews/home.html',
    'previews/login.html'
  ];

  const outDir = '../previews/screenshots';
  if (!fs.existsSync(outDir)) fs.mkdirSync(outDir, { recursive: true });

  const browser = await puppeteer.launch({ args: ['--no-sandbox','--disable-setuid-sandbox'] });
  const page = await browser.newPage();
  await page.setViewport({ width: 1200, height: 900 });

  for (const p of pages) {
    const url = `http://127.0.0.1:8000/${p}`;
    console.log('Capturing', url);
    await page.goto(url, { waitUntil: 'networkidle2', timeout: 30000 });
    const name = p.split('/').pop().replace('.html','');
    await page.screenshot({ path: `${outDir}/${name}.png`, fullPage: true });
  }

  await browser.close();
  console.log('Screenshots saved to', outDir);
})();
