(function () {
  'use strict';

  // ---------- Speicher (localStorage darf fehlen oder gesperrt sein) ----------
  var KEY = 'crashkurs-csharp-v1';
  var state = { done: {}, theme: null };
  try {
    var saved = JSON.parse(localStorage.getItem(KEY) || 'null');
    if (saved && typeof saved === 'object') {
      state.done = saved.done || {};
      state.theme = saved.theme || null;
    }
  } catch (e) { /* ohne Speicher weiterarbeiten */ }
  function save() {
    try { localStorage.setItem(KEY, JSON.stringify(state)); } catch (e) { /* egal */ }
  }

  // ---------- Hell/Dunkel ----------
  function applyTheme() {
    var dark = state.theme ? state.theme === 'dark'
      : !!(window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches);
    document.documentElement.setAttribute('data-theme', dark ? 'dark' : 'light');
  }
  applyTheme();
  document.getElementById('theme').addEventListener('click', function () {
    state.theme = document.documentElement.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
    applyTheme();
    save();
  });

  // ---------- Syntax-Highlighting ----------
  function esc(s) { return s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); }
  function span(cls, s) { return '<span class="t-' + cls + '">' + esc(s) + '</span>'; }

  var KW = {};
  ('abstract as base bool break byte case catch char class const continue default delegate do double else enum ' +
   'false finally float for foreach get if in int interface internal is lock long namespace new null object out ' +
   'override params partial private protected public readonly ref return set static string struct switch this ' +
   'throw true try typeof using virtual void volatile while var value').split(' ').forEach(function (k) { KW[k] = 1; });

  // Reihenfolge: Kommentar | String/Char | Präprozessor | Zahl | Bezeichner
  var CS = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/)|(@"(?:[^"]|"")*"|\$?"(?:\\.|[^"\\\n])*"|'(?:\\.|[^'\\\n])+')|(^[ \t]*#[a-z]+[^\n]*)|\b(\d[\d_]*(?:\.\d+)?[fFdDmMlL]?)\b|([A-Za-z_]\w*)/gm;
  function highlightCs(src) {
    var out = '', last = 0, m;
    CS.lastIndex = 0;
    while ((m = CS.exec(src))) {
      out += esc(src.slice(last, m.index));
      last = CS.lastIndex;
      if (m[1]) out += span('com', m[1]);
      else if (m[2]) out += span('str', m[2]);
      else if (m[3]) out += span('com', m[3]);
      else if (m[4]) out += span('num', m[4]);
      else {
        var id = m[5];
        var next = src.slice(last).match(/^\s*(.)/);
        var before = src.slice(0, m.index).match(/(\S)\s*$/);
        if (KW[id]) out += span('kw', id);
        else if (next && next[1] === '(') out += span('fn', id);
        else if (/^[A-Z]/.test(id) && !(before && before[1] === '.')) out += span('type', id);
        else out += esc(id);
      }
    }
    return out + esc(src.slice(last));
  }

  // Reihenfolge: Kommentar | Tag-Anfang | Attribut="Wert" | Tag-Ende
  var XAML = /(<!--[\s\S]*?-->)|(<\/?)([\w:.]+)|([\w:.]+)(\s*=\s*)("[^"]*")|(\/?>)/g;
  function highlightXaml(src) {
    var out = '', last = 0, m;
    XAML.lastIndex = 0;
    while ((m = XAML.exec(src))) {
      out += esc(src.slice(last, m.index));
      last = XAML.lastIndex;
      if (m[1]) out += span('com', m[1]);
      else if (m[2]) out += esc(m[2]) + span('tag', m[3]);
      else if (m[4]) out += span('attr', m[4]) + esc(m[5]) + span('str', m[6]);
      else out += esc(m[7]);
    }
    return out + esc(src.slice(last));
  }

  Array.prototype.forEach.call(document.querySelectorAll('.code'), function (box) {
    var code = box.querySelector('code');
    var text = code.textContent;
    try {
      if (code.className === 'lang-cs') code.innerHTML = highlightCs(text);
      else if (code.className === 'lang-xaml') code.innerHTML = highlightXaml(text);
    } catch (e) { code.textContent = text; }

    // Kopier-Button
    var btn = box.querySelector('.copy');
    btn.addEventListener('click', function () {
      function ok() {
        btn.textContent = 'Kopiert ✓';
        setTimeout(function () { btn.textContent = 'Kopieren'; }, 1500);
      }
      function fallback() {
        var ta = document.createElement('textarea');
        ta.value = text;
        ta.style.position = 'fixed';
        ta.style.opacity = '0';
        document.body.appendChild(ta);
        ta.select();
        try { document.execCommand('copy'); ok(); } catch (e) { btn.textContent = 'Strg+C drücken'; }
        document.body.removeChild(ta);
      }
      if (navigator.clipboard && navigator.clipboard.writeText) navigator.clipboard.writeText(text).then(ok, fallback);
      else fallback();
    });
  });

  // ---------- Navigation aus den Sektionen bauen ----------
  var sections = Array.prototype.slice.call(document.querySelectorAll('section[data-nav]'));
  var nav = document.getElementById('nav');
  var links = {};
  var group = null, total = 0;
  sections.forEach(function (sec) {
    var min = parseInt(sec.getAttribute('data-min'), 10) || 0;
    total += min;
    if (sec.getAttribute('data-group') !== group) {
      group = sec.getAttribute('data-group');
      var g = document.createElement('div');
      g.className = 'group';
      g.textContent = group;
      nav.appendChild(g);
    }
    var a = document.createElement('a');
    a.href = '#' + sec.id;
    a.innerHTML = '<span class="label"></span><span class="min"></span>';
    a.firstChild.textContent = sec.getAttribute('data-nav');
    a.lastChild.textContent = min ? min + ' min' : '';
    nav.appendChild(a);
    links[sec.id] = a;

    // Zeitangabe unter der Überschrift
    var h2 = sec.querySelector('h2');
    if (h2 && min) {
      var meta = document.createElement('div');
      meta.className = 'meta';
      meta.textContent = '⏱ ca. ' + min + ' Minuten';
      h2.parentNode.insertBefore(meta, h2.nextSibling);
    }

    // Checkbox pro Übung und pro Sektion
    Array.prototype.forEach.call(sec.querySelectorAll('.task'), function (task, i) {
      task.insertBefore(makeCheck(sec.id + '-t' + (i + 1), 'geschafft'), task.firstChild);
    });
    var wrap = document.createElement('div');
    wrap.className = 'secdone';
    wrap.appendChild(makeCheck('sec-' + sec.id, 'Diesen Abschnitt habe ich erledigt'));
    sec.appendChild(wrap);
  });
  var totalEl = document.getElementById('total-time');
  if (totalEl) totalEl.textContent = Math.floor(total / 60) + ' h ' + (total % 60) + ' min';

  function makeCheck(id, text) {
    var label = document.createElement('label');
    label.className = 'check';
    var input = document.createElement('input');
    input.type = 'checkbox';
    input.setAttribute('data-id', id);
    label.appendChild(input);
    label.appendChild(document.createTextNode(text));
    return label;
  }

  // ---------- Fortschritt ----------
  var boxes = Array.prototype.slice.call(document.querySelectorAll('input[type=checkbox][data-id]'));
  function updateProgress() {
    var n = 0;
    boxes.forEach(function (b) { if (b.checked) n++; });
    var pct = boxes.length ? Math.round(100 * n / boxes.length) : 0;
    document.getElementById('bar').style.width = pct + '%';
    document.getElementById('progress-text').textContent = n + ' von ' + boxes.length + ' Häkchen · ' + pct + ' % · gesamt ca. ' +
      Math.floor(total / 60) + ' h ' + (total % 60) + ' min';
    sections.forEach(function (sec) {
      links[sec.id].classList.toggle('done', !!state.done['sec-' + sec.id]);
    });
  }
  boxes.forEach(function (b) {
    var id = b.getAttribute('data-id');
    b.checked = !!state.done[id];
    b.addEventListener('change', function () {
      if (b.checked) state.done[id] = 1; else delete state.done[id];
      save();
      updateProgress();
    });
  });
  updateProgress();

  // ---------- aktuelle Position hervorheben ----------
  var ticking = false;
  function spy() {
    ticking = false;
    var current = null;
    for (var i = 0; i < sections.length; i++) {
      if (sections[i].classList.contains('hidden')) continue;
      if (sections[i].getBoundingClientRect().top <= 120) current = sections[i];
      else if (!current) { current = sections[i]; break; }
    }
    sections.forEach(function (sec) { links[sec.id].classList.toggle('active', sec === current); });
  }
  window.addEventListener('scroll', function () {
    if (!ticking) { ticking = true; (window.requestAnimationFrame || setTimeout)(spy); }
  });
  spy();

  // ---------- Suche: blendet Abschnitte ohne Treffer aus ----------
  var search = document.getElementById('search');
  var nohit = document.createElement('div');
  nohit.id = 'nohit';
  nohit.textContent = 'Kein Abschnitt enthält diesen Begriff.';
  nohit.style.display = 'none';
  nav.appendChild(nohit);
  search.addEventListener('input', function () {
    var q = search.value.trim().toLowerCase();
    var hits = 0;
    sections.forEach(function (sec) {
      var hit = !q || sec.textContent.toLowerCase().indexOf(q) >= 0;
      if (hit) hits++;
      sec.classList.toggle('hidden', !hit);
      links[sec.id].classList.toggle('hidden', !hit);
    });
    nohit.style.display = hits ? 'none' : 'block';
    spy();
  });
})();
