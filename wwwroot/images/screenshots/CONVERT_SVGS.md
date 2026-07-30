### Converting SVG screenshots to PNG

This repository contains SVG placeholder screenshots under:

  wwwroot/images/screenshots

Use the included Node script (uses Puppeteer) to convert all SVG files in that folder into PNG files.

Steps (default size 1200x800):

1. Install dependencies

   npm install

2. Run the converter (defaults are written below):

   npm run convert-screenshots

   Or with explicit parameters:

   node scripts/convert-svg-to-png.js --input wwwroot/images/screenshots --output wwwroot/images/screenshots/png --width 1200 --height 800

3. Commit the generated PNG files (the script does NOT commit automatically):

   git add wwwroot/images/screenshots/png/*
   git commit -m "Add converted PNG screenshots"
   git push

Notes:
- Puppeteer will download a recent Chromium binary on `npm install` (this can take time and network data).
- If you prefer not to download Chromium, you can point Puppeteer to your local Chrome by setting the PUPPETEER_EXECUTABLE_PATH environment variable.
- The script renders the SVGs into a PNG at the given width/height and preserves transparency.
