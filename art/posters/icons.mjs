// The little pictures in the menus, drawn as lines and saved as one sheet of 4 x 4.   node art/posters/icons.mjs
import { createRequire } from 'module'; import fs from 'fs'; import path from 'path'; import { fileURLToPath } from 'url'
const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..'), puppeteer = createRequire(root + '/.work/')('puppeteer-core')
const I = [
  /* lift   */ '<rect x="14" y="8" width="36" height="48" rx="4"/><path d="M32 8v48M22 27l4-5 4 5M34 35l4 5 4-5"/>',
  /* jump   */ '<circle cx="34" cy="11" r="5"/><path d="M34 21l-4 14 10 6-2 11M30 35l-9 6-8-3M24 25l10-4 9 8 8-3M14 57h36"/>',
  /* chart  */ '<path d="M9 9v46h46M17 45l11-12 9 7 16-22M43 18h10v10"/>',
  /* vault  */ '<rect x="8" y="9" width="48" height="44" rx="4"/><circle cx="32" cy="31" r="12"/><path d="M32 14v7M32 41v7M15 31h7M42 31h7M16 53v4M48 53v4"/>',
  /* crouch */ '<circle cx="40" cy="21" r="5.5"/><path d="M36 30L22 34l-3 10 13 1-4 11M22 34l-6 9M36 30l3 12 9 3M10 57h44"/>',
  /* flask  */ '<path d="M25 8h14M28 8v16L13 50a4.500 4.500 0 0 0 4 6h30a4.500 4.500 0 0 0 4-6L36 24V8M20 40h24"/><circle cx="29" cy="48" r="1.500"/><circle cx="37" cy="46" r="1.500"/>',
  /* torch  */ '<path d="M8 27h24l9-7v24l-9-7H8zM22 27v10M49 32h8M48 21l6-5M48 43l6 5"/>',
  /* stairs */ '<path d="M8 12h12v11h12v11h12v11h12v11M48 12v20M41 26l7 7 7-7"/>',
  /* double */ '<path d="M16 34l16-14 16 14M16 48l16-14 16 14M22 13l10-7 10 7"/>',
  /* planet */ '<circle cx="32" cy="32" r="15"/><path d="M20 41c-9 6-15 9-16 7-2-3 9-13 25-22S58 13 60 16c1 2-4 7-12 13"/>',
  /* watch  */ '<circle cx="32" cy="36" r="20"/><path d="M32 16V8M26 8h12M47 21l4-4M32 36V25M32 36l8 5"/>',
  /* sliders*/ '<path d="M8 17h28M48 17h8M8 32h8M28 32h28M8 47h24M44 47h12"/><circle cx="42" cy="17" r="6"/><circle cx="22" cy="32" r="6"/><circle cx="38" cy="47" r="6"/>',
  /* case   */ '<rect x="7" y="20" width="50" height="34" rx="4"/><path d="M23 20v-6a4 4 0 0 1 4-4h10a4 4 0 0 1 4 4v6M7 35h18M39 35h18"/><rect x="25" y="30" width="14" height="10" rx="2"/>',
  /* ghost  */ '<path d="M8 8v48M8 8h20v13M8 56h20V43M8 24h8M8 40h8M28 32h28M46 21l11 11-11 11"/>',
  /* duck   */ '<path d="M20 26c-4-10 4-17 12-17s14 7 12 15c-1 4-3 5-3 8 5 0 10-1 15-5 2 14-6 27-24 27C16 54 8 46 10 37c1-5 6-8 11-7M20 22l-10-1c1 5 4 7 10 7"/><circle cx="29" cy="20" r="1.800"/>',
  /* lock   */ '<rect x="14" y="28" width="36" height="28" rx="4"/><path d="M21 28v-8a11 11 0 0 1 22 0v8M32 39v7"/>' ]
const h = `<style>body{margin:0;width:1024px;display:grid;grid-template-columns:repeat(4,256px)}svg{width:256px;height:256px;padding:26px;box-sizing:border-box;fill:none;stroke:#fff;stroke-width:3.600;stroke-linecap:round;stroke-linejoin:round}</style>${I.map(p => `<svg viewBox="0 0 64 64">${p}</svg>`).join('')}`
const b = await puppeteer.launch({ executablePath: '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome', headless: true }), t = await b.newPage(); await t.setViewport({ width: 1024, height: 1024 }); await t.setContent(h)
fs.mkdirSync(root + '/game/Assets/Resources/UI', { recursive: true }); await t.screenshot({ path: root + '/game/Assets/Resources/UI/icons.png', omitBackground: true }); await b.close()
