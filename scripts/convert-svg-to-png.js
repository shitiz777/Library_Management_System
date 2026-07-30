#!/usr/bin/env node

// scripts/convert-svg-to-png.js
// Usage: node scripts/convert-svg-to-png.js [--input ./wwwroot/images/screenshots] [--output ./wwwroot/images/screenshots/png] [--width 1200] [--height 800]

const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

// parse args (very small parser)
const argv = require('process').argv.slice(2);
function getArg(name, defaultValue) {
  const idx = argv.indexOf(name);
  if (idx === -1) return defaultValue;
  const val = argv[idx + 1];
  return val && !val.startsWith('--') ? val : defaultValue;
}

const inputDir = path.resolve(getArg('--input', 'wwwroot/images/screenshots'));
const outputDir = path.resolve(getArg('--output', path.join(inputDir, 'png')));
const width = parseInt(getArg('--width', '1200'), 10) || 1200;
const height = parseInt(getArg('--height', '800'), 10) || 800;

(async () => {
  try {
    if (!fs.existsSync(inputDir)) {
      console.error('Input directory does not exist:', inputDir);
      process.exit(1);
    }
    if (!fs.existsSync(outputDir)) fs.mkdirSync(outputDir, { recursive: true });

    // lazy-load puppeteer to give clearer error if not installed
    let puppeteer;
    try {
      puppeteer = require('puppeteer');
    } catch (e) {
      console.error('Puppeteer is not installed. Run `npm install` first.');
      process.exit(1);
    }

    const browser = await puppeteer.launch({ args: ['--no-sandbox', '--disable-setuid-sandbox'] });
    const page = await browser.newPage();
    await page.setViewport({ width, height });

    const files = fs.readdirSync(inputDir)
      .filter(f => f.match(/\.(svg)$/i));

    if (files.length === 0) {
      console.log('No SVG files found in', inputDir);
      await browser.close();
      process.exit(0);
    }

    for (const file of files) {
      const svgPath = path.join(inputDir, file);
      const svg = fs.readFileSync(svgPath, 'utf8');

      // Ensure the SVG scales to viewport by wrapping into an HTML document
      const html = `<!doctype html><html><head><meta charset="utf-8"><style>html,body{margin:0;height:100%;background:transparent}svg{display:block;width:100%;height:100%}</style></head><body>${svg}</body></html>`;
      await page.setContent(html, { waitUntil: 'networkidle0' });

      const name = path.basename(file, path.extname(file));
      const outPath = path.join(outputDir, `${name}.png`);

      await page.screenshot({ path: outPath, omitBackground: true });
      console.log('Wrote', outPath);
    }

    await browser.close();

    console.log('\nDone. PNGs are in:', outputDir);
    console.log('To add them to git:');
    console.log(`  git add ${path.relative(process.cwd(), outputDir)}/*`);
    console.log('  git commit -m "Add converted PNG screenshots"');
    console.log('  git push');

  } catch (err) {
    console.error('Error:', err);
    process.exit(1);
  }
})();
