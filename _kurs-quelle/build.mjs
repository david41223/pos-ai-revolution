// Baut ../crashkurs.html aus teile/*.html + style.css + app.js.
//   node build.mjs                 -> crashkurs.html schreiben
//   node build.mjs --check <dir>   -> zusätzlich alle Codeblöcke mit check=... als Projekte nach <dir> schreiben (zum Kompilieren)
//
// Direktiven in den Teilen (jeweils eine ganze Zeile):
//   @@cs | @@xaml | @@txt  [check=ordner/Datei.cs] [title=Text]   ... Code ...   @@end
//   @@include cs loesungen/01_.../Datei.cs      (fügt die echte, kompilierte Lösungsdatei ein)
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const dir = path.dirname(fileURLToPath(import.meta.url));
const root = path.join(dir, '..');
const esc = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
const LABEL = { cs: 'C#', xaml: 'XAML', txt: 'Ausgabe' };
const checks = {};

function block(lang, code, title) {
  code = code.replace(/^﻿/, '').replace(/\r\n/g, '\n').replace(/\s+$/, '');
  return `<div class="code"><div class="codehead"><span>${esc(title || LABEL[lang])}</span>` +
    `<button type="button" class="copy">Kopieren</button></div><pre><code class="lang-${lang}">${esc(code)}</code></pre></div>`;
}

function convert(src, name) {
  const out = [];
  const lines = src.split('\n');
  for (let i = 0; i < lines.length; i++) {
    const l = lines[i];
    let m;
    if ((m = l.match(/^@@include (\w+) (\S+)$/))) {
      out.push(block(m[1], fs.readFileSync(path.join(root, m[2]), 'utf8'), path.basename(m[2])));
    } else if ((m = l.match(/^@@(cs|xaml|txt)(?: check=(\S+))?(?: title=(.+))?$/))) {
      const start = i + 1;
      const buf = [];
      for (i++; i < lines.length && lines[i] !== '@@end'; i++) buf.push(lines[i]);
      if (i >= lines.length) throw new Error(`${name}:${start} @@end fehlt`);
      const code = buf.join('\n');
      if (m[2]) {
        if (checks[m[2]]) throw new Error(`${name}:${start} check-Pfad doppelt: ${m[2]}`);
        checks[m[2]] = code;
      }
      out.push(block(m[1], code, m[3] || (m[2] ? path.basename(m[2]) : null)));
    } else if ((m = l.match(/^@@row (.+?) \| ([\d ]*)\| (.*)$/))) {
      // Zeile der Konzept-Matrix:  @@row Konzept | 1 3 8 | Modul-Link
      const set = new Set(m[2].trim().split(/\s+/).filter(Boolean));
      let cells = '';
      for (let k = 1; k <= 9; k++) cells += `<td>${set.has(String(k)) ? '<span class="dot">●</span>' : ''}</td>`;
      out.push(`<tr><td>${m[1]}</td>${cells}<td class="n">${set.size}</td><td>${m[3]}</td></tr>`);
    } else if (l.startsWith('@@')) {
      throw new Error(`${name}:${i + 1} unbekannte Direktive: ${l}`);
    } else {
      out.push(l);
    }
  }
  return out.join('\n');
}

const parts = fs.readdirSync(path.join(dir, 'teile')).filter(f => f.endsWith('.html')).sort();
const body = parts.map(f => convert(fs.readFileSync(path.join(dir, 'teile', f), 'utf8'), f)).join('\n');
const js = fs.readFileSync(path.join(dir, 'app.js'), 'utf8');
if (js.includes('</script')) throw new Error('app.js darf kein </script enthalten');

const html = `<!DOCTYPE html>
<html lang="de">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>C#/WPF/Threading-Crashkurs</title>
<style>
${fs.readFileSync(path.join(dir, 'style.css'), 'utf8')}
</style>
</head>
<body>
<aside id="sidebar">
  <div class="side-head">
    <div class="side-title">C# · WPF · Threading<small>Crashkurs für die Praktische Arbeit</small></div>
    <button type="button" id="theme" title="Hell/Dunkel umschalten" aria-label="Hell/Dunkel umschalten">◐</button>
  </div>
  <div class="progress" title="Fortschritt"><div id="bar"></div></div>
  <div id="progress-text" class="progress-text"></div>
  <input type="search" id="search" placeholder="Suchen (z. B. Dispatcher, ListBox) …" aria-label="Kurs durchsuchen">
  <nav id="nav"></nav>
</aside>
<main id="main">
${body}
</main>
<script>
${js}
</script>
</body>
</html>
`;
fs.writeFileSync(path.join(root, 'crashkurs.html'), html);
console.log(`crashkurs.html: ${(html.length / 1024).toFixed(0)} KB, ${parts.length} Teile, ${Object.keys(checks).length} prüfbare Codeblöcke`);

// --check: Codeblöcke als Projekte herausschreiben
const ci = process.argv.indexOf('--check');
if (ci > 0) {
  const outDir = process.argv[ci + 1];
  fs.rmSync(outDir, { recursive: true, force: true });
  const projects = new Set();
  for (const [file, code] of Object.entries(checks)) {
    const target = path.join(outDir, file);
    fs.mkdirSync(path.dirname(target), { recursive: true });
    fs.writeFileSync(target, code + '\n');
    projects.add(file.split('/')[0]);
  }
  // Einstellungen wie ein neues WPF-Projekt in Visual Studio (nur ohne Nullable-Warnungen), als Bibliothek gebaut
  const csproj = `<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Library</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>disable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
  </PropertyGroup>
</Project>
`;
  for (const p of projects) fs.writeFileSync(path.join(outDir, p, p + '.csproj'), csproj);
  console.log(`${projects.size} Prüfprojekte nach ${outDir} geschrieben`);
}
