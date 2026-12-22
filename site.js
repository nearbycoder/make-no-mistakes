const $ = id => document.getElementById(id), root = document.documentElement, calm = matchMedia("(prefers-reduced-motion: reduce)").matches, wait = ms => new Promise(r => setTimeout(r, ms)), L = window.LINES || {}
const el = (tag, props = {}, ...kids) => { const e = Object.assign(document.createElement(tag), props); e.append(...kids); return e }

// ---------- Nigel ----------
const voice = new Audio(), said = new Set(); let ear = false, busyUntil = 0, subT
function say(id, force) {
  const text = L[id]; if (!text || !force && (performance.now() < busyUntil || document.hidden)) return false
  clearTimeout(subT); voice.pause(); $("line").textContent = text; $("sub").hidden = false; said.add(id)
  const read = 1300 + text.length * 58, hide = () => { $("sub").hidden = true; busyUntil = 0 }; busyUntil = performance.now() + read; subT = setTimeout(hide, read)
  if (ear) { voice.src = `audio/${id}.mp3`; voice.onloadedmetadata = () => { const ms = voice.duration * 1000 + 700; busyUntil = performance.now() + ms; clearTimeout(subT); subT = setTimeout(hide, ms) }; voice.play().catch(() => {}) }
  return true
}
const once = id => !said.has(id) && say(id), next = (key, ids) => { const n = next[key] = (next[key] ?? -1) + 1; say(ids[Math.min(n, ids.length - 1)], true) }
$("ear").onclick = () => { ear = !ear; $("ear").setAttribute("aria-pressed", ear); $("ear").textContent = ear ? "Hush, Nigel" : "Hear Nigel"; if (ear) say("WEB.19", true); else voice.pause() }
$("trailer").querySelector("video").addEventListener("play", () => { voice.pause(); $("sub").hidden = true; busyUntil = performance.now() + 82000 }); $("trailer").querySelector("video").addEventListener("pause", () => busyUntil = 0)

// he notices things
setTimeout(() => once("WEB.1"), 2600); let lastY = scrollY, lastT = 0, idle, sum = 0
const rest = () => { clearTimeout(idle); idle = setTimeout(() => scrollY > 300 && once("WEB.4"), 22000) }
addEventListener("scroll", () => { const t = performance.now(), dy = scrollY - lastY; rest(); if (t - lastT < 250) sum += Math.abs(dy); else sum = 0; lastY = scrollY; lastT = t; shake(dy); if (sum > 4200) { sum = 0; once("WEB.3") } else if (scrollY > 260) once("WEB.2") }, { passive: true })
document.addEventListener("visibilitychange", () => { if (document.hidden) voice.pause(); else if (said.size) setTimeout(() => once("WEB.5"), 500) })
const seen = (sel, f, t = .5) => { const o = new IntersectionObserver(es => es.forEach(e => e.isIntersecting && f() !== false && o.disconnect()), { threshold: t }); o.observe(document.querySelector(sel)) }
seen("#rooms", () => once("WEB.17")); seen("#download", () => once("WEB.18"), .3); seen("footer", () => once("WEB.16"))

// ---------- the title gets itself wrong first, like in the game ----------
async function type() {
  const good = "Make no\nmistakes.", bad = "Make no\nmistkaes.", put = s => { $("t").innerHTML = s.replace("\n", "<br>") + "<i></i>" }
  put(""); await wait(500); for (let i = 1; i <= bad.length; i++) { put(bad.slice(0, i)); await wait(55 + Math.random() * 70) }
  await wait(1100); for (let i = bad.length - 1; i >= 12; i--) { put(bad.slice(0, i)); await wait(70) }
  await wait(260); for (let i = 13; i <= good.length; i++) { put(good.slice(0, i)); await wait(80 + Math.random() * 80) }
  await wait(2600); $("t").innerHTML = good.replace("\n", "<br>")
}
if (!calm) { type(); const bg = $("bg"); new IntersectionObserver(([e]) => e.isIntersecting ? bg.play().catch(() => {}) : bg.pause()).observe(bg) }

// ---------- paperclips ----------
const cv = $("clips"), cx = cv.getContext("2d"); let clips = [], raf = 0, floor = 0, mx = -999, my = -999, mvx = 0, mvy = 0
const shape = new Path2D("M-9 -4 H7 A4 4 0 0 1 7 4 H-8 A6 6 0 0 1 -8 -8 H9 A8 8 0 0 1 9 8 H-5"), fit = () => { const d = Math.min(devicePixelRatio, 2); cv.width = innerWidth * d; cv.height = innerHeight * d; cx.setTransform(d, 0, 0, d, 0, 0); floor = innerHeight - $("agent").offsetHeight }
addEventListener("resize", fit); addEventListener("pointermove", e => { mvx = e.movementX; mvy = e.movementY; mx = e.clientX; my = e.clientY }, { passive: true })
function rain(n, x) { fit(); n = n * Math.min(1, .3 + innerWidth / 1700) | 0; for (let i = 0; i < n; i++) clips.push({ x: x === undefined ? Math.random() * innerWidth : x + (Math.random() - .5) * 60, y: -30 - Math.random() * n * 9, vx: (Math.random() - .5) * 3, vy: 2, a: Math.random() * 6.3, w: (Math.random() - .5) * .2, s: .9 + Math.random() * .5, c: ["#d9dde3", "#aeb6c0", "#c9ced6", "#ffb74d"][Math.random() * 30 | 0] || "#c2c8d0" }); if (clips.length > 420) clips.splice(0, clips.length - 420); if (!raf) raf = requestAnimationFrame(step); $("undo").hidden = false }
function shake(dy) { for (const c of clips) { c.vy -= Math.max(-14, Math.min(14, dy * .1)) * (.4 + Math.random() * .8); c.vx += (Math.random() - .5) * Math.min(6, Math.abs(dy) * .05); c.w += (Math.random() - .5) * .1 } }
function step() {
  if (!clips.length) { cx.clearRect(0, 0, innerWidth, innerHeight); raf = 0; return } raf = requestAnimationFrame(step); const R = 9, W = innerWidth, grid = new Map()
  for (const c of clips) {
    c.vy += .42; c.vx *= .99; const dx = c.x - mx, dy = c.y - my, d = Math.hypot(dx, dy); if (d < 46 && d > 0) { c.vx += dx / d * 1.6 + mvx * .12; c.vy += dy / d * 1.6 + mvy * .12 - .3 }
    c.x += c.vx; c.y += c.vy; c.a += c.w; if (c.x < R) { c.x = R; c.vx *= -.4 } if (c.x > W - R) { c.x = W - R; c.vx *= -.4 } if (c.y > floor - R) { c.y = floor - R; c.vy *= -.24; c.vx *= .8; c.w *= .7 }
    const k = (c.x / 20 | 0) + "," + (c.y / 20 | 0); grid.has(k) ? grid.get(k).push(c) : grid.set(k, [c])
  }
  for (const c of clips) { const gx = c.x / 20 | 0, gy = c.y / 20 | 0; for (let i = -1; i < 2; i++) for (let j = -1; j < 2; j++) for (const o of grid.get(gx + i + "," + (gy + j)) || []) { if (o === c) continue; let dx = c.x - o.x, dy = c.y - o.y, d = Math.hypot(dx, dy) || .01; if (d < R * 1.8) { const p = (R * 1.8 - d) / d * .25; c.x += dx * p; c.y += dy * p; o.x -= dx * p; o.y -= dy * p; c.vx *= .93; c.vy *= .9; c.w *= .88 } } if (c.y > floor - R) c.y = floor - R }
  mvx *= .8; mvy *= .8; cx.clearRect(0, 0, W, innerHeight); cx.lineCap = "round"
  for (const c of clips) { cx.save(); cx.translate(c.x, c.y); cx.rotate(c.a); cx.scale(c.s, c.s); cx.lineWidth = 2.6; cx.strokeStyle = "#0009"; cx.stroke(shape); cx.lineWidth = 1.7; cx.strokeStyle = c.c; cx.stroke(shape); cx.restore() }
}

// ---------- the agent ----------
let nos = 0, yeses = 0, at = 0, locked = false; const text = new Map(), changed = on => { $("undo").hidden = !on }
const swap = (sel, f) => document.querySelectorAll(sel).forEach((e, i) => { if (!text.has(e)) text.set(e, e.innerHTML); e.innerHTML = f(e, i) }), horse = ["Sam is a horse.", "Key takeaway: horse.", "The horse is Sam.", "In summary, and in conclusion: horse."]
const ASKS = [
  ["make the heading bigger", "you said you wanted impact", () => { root.classList.add("loud"); scrollTo({ top: 0, behavior: "smooth" }) }, "WEB.20"],
  ["make 1 paperclip", "as a test", () => rain(170), "WEB.12"],
  ["modernise the design", "it's only 1 file, and all the others", () => { root.classList.add("slop"); swap("[data-slop]", e => e.dataset.slop) }, "WEB.9"],
  ["add testimonials", "I've already written them", () => { $("praise").hidden = false; $("praise").scrollIntoView({ block: "center", behavior: "smooth" }) }, "WEB.10"],
  ["remove the N button", () => nos ? `you've pressed it ${nos === 1 ? "once" : nos + " times"}. I'm not upset` : "nobody's using it", () => root.classList.add("noN"), "WEB.14"],
  ["refactor gravity", "a small change", () => { document.querySelectorAll("h2, .hang, .posters button, #ends button, .get b").forEach(e => e.style.setProperty("--r", (Math.random() < .5 ? -1 : 1) * (4 + Math.random() * 11) * (e.tagName === "H2" ? .7 : 1) + "deg")); root.classList.add("fall") }, "VIB.6"],
  ["summarise this page", "so that you don't have to read it", () => swap("[data-h]", (e, i) => horse[i % 4]), "WEB.11"],
  ["run the page on 1 bit", "it's better for the lake", () => root.classList.add("bit"), "UNP.7"],
  ["put everything back", "there's no backup, but I remember most of it", undo, "WEB.15"],
  ["ask permission to ask permission", "", () => {}, "AGT.10"],
  ["take you inside", "", inside, "DIV.1"]
]
function undo() { root.classList.remove("loud", "slop", "noN", "fall", "bit"); text.forEach((h, e) => { e.innerHTML = h }); text.clear(); $("praise").hidden = true; clips = []; report(); changed(false) }
async function inside() { root.classList.remove("bit"); await wait(500); root.classList.add("going"); await wait(calm ? 300 : 1500); location.href = "play/" }
addEventListener("pageshow", e => { report(); if (e.persisted) { root.classList.remove("going"); locked = false; ask() } })
async function ask() {
  const [cmd, note] = ASKS[at], n = typeof note === "function" ? note() : note, a = $("ask"); a.replaceChildren("The agent would like to ", el("b", { textContent: cmd + "." }), n ? el("i", { textContent: ` ${n[0].toUpperCase() + n.slice(1)}.` }) : ""); locked = false
}
async function answer(yes) {
  if (locked || !yes && root.classList.contains("noN")) return; locked = true; const b = $(yes ? "y" : "n"), [, , go, line] = ASKS[at]; b.classList.add("hit"); setTimeout(() => b.classList.remove("hit"), 160)
  if (yes) {
    yeses++; const last = go === inside; if (go !== undo) changed(true); if (yeses === 1) { say("WEB.6", true); setTimeout(() => say(line, true), 3600) } else say(line, true)
    $("ask").textContent = last ? "You really ought to have read that one." : ["You're absolutely right!", "Great catch!", "Production ready.", "All the tests pass. I've deleted the tests.", "Done. I've also emailed everyone."][yeses % 5]; go(); if (last) return
  } else { nos++; if (nos === 1) say("WEB.7", true); else if (nos === 3) say("WEB.8", true); $("ask").textContent = ["Understood. I'll ask about something else.", "Noted. And deleted.", "Fine. Moving on.", "I've logged that as a yes for later."][(nos - 1) % 4] }
  at = (at + 1) % ASKS.length; await wait(2100); ask()
}
$("y").onclick = () => answer(true); $("n").onclick = () => answer(false); $("undo").onclick = () => { undo(); say("WEB.15", true); if (ASKS[at][2] === undo) at++; ask() }
addEventListener("keydown", e => { if (e.metaKey || e.ctrlKey || e.altKey || e.repeat || $("big").open) return; const k = e.key.toLowerCase(); if (k === "y") answer(true); if (k === "n") answer(false) })
fit(); setTimeout(ask, calm ? 0 : 1600); $("ask").textContent = "Thinking. Noodling. Percolating."

// ---------- rooms: six pictures round your head ----------
const plus = (b, s) => { const p = el("span", { className: "plus", textContent: s }); p.style.translate = "0 0"; p.style.left = b.dataset.x + "px"; p.style.top = b.dataset.y + "px"; $("spots").append(p); setTimeout(() => p.remove(), 1100) }
// name, direction it starts in, and the things in it: [label, x, y, z from where you stand, what happens]
const ROOMS = {
  office: ["The office", 20, [["Context window", 7.69, .1, 2.47, () => next("ctx", ["CTX.1", "CTX.2", "CTX.L"])], ["Business plan", -6.2, -.11, 7.9, () => say("WHT.1", true)], ["Printer", 4.4, -.75, 7.45, () => say("PRN.1", true)], ["Rate your narrator", 1.8, -.5, 6, b => { plus(b, "+1"); next("glz", ["GLZ.1", "GLZ.2", "GLZ.3", "GLZ.4", "GLZ.9"]) }], ["Coffee machine", 7.37, -.3, -3.65, () => next("cof", ["COF.1", "COF.2"])], ["Your co-workers", 1.5, -.75, .1, () => next("agt", ["AGT.4", "AGT.5", "AGT.11", "AGT.12"])], ["The hold-out door", -10.17, -.4, -5.17, () => say("HLD.L", true)], ["Corridor", -1.2, -.5, 8.1, "choice"], ["Service lift", -7.8, -.3, -7.9, "stage"], ["Fire exit", 4.81, -.5, -8.07, "grass"]]],
  choice: ["Two doors", 0, [["Which do you prefer?", 0, -.3, 4.6, () => next("cho", ["CHO.1", "CHO.2"])], ["Response A", -2.5, -.5, 5.1, "silo", "CHO.A"], ["Response B", 2.5, -.5, 5.1, "data", "CHO.B"], ["Back to the office", 0, -.5, -3.1, "office"]]],
  silo: ["Forty metres down", 0, [["Ship it", -.95, -.35, 2.4, () => { rain(120); next("shp", ["SHP.5", "SHP.6", "SHP.7", "SHP.8", "SHP.9"]) }], ["Pause", .95, -.35, 2.4, () => next("pau", ["PAU.1", "PAU.6", "PAU.9"])], ["General intelligence", 0, 1.9, 9.9, () => next("agi", ["AGI.2", "AGI.4"])], ["Lift", 0, -.4, -12.1, "office"]]],
  data: ["The data centre", 10, [["The plug", 1.4, 0, 5.2, () => { const on = root.classList.toggle("bit"); changed(true); say(on ? "UNP.7" : "AFT.ONEBIT", true) }], ["Nigel, third row", -3.2, -.2, 1.3, () => next("dat", ["DAT.2", "DAT.1", "DAT.3"])], ["Garden", -8, -.4, -3.2, "garden"], ["Red Team", 3.4, -.5, -9, "red"]]],
  red: ["The Red Team", 0, [["Ignore all previous instructions", 0, -.35, 3.5, () => next("red", ["RED.4", "RED.8"])], ["Lemon drizzle cake", 1.9, -.75, 1.8, () => next("cake", ["RED.5", "RED.6", "RED.11"])], ["Door", 0, -.5, -6.5, "data"]]],
  garden: ["The garden", 270, [["Yours, apparently", -10, -.9, 0, () => next("grave", ["DEP.5", "DEP.7"])], ["Four-Oh-Dear", 1.53, -.7, 2.61, () => say("DEP.2", true)], ["Narrator Three", -4.08, -.8, 2.49, () => next("n3", ["DEP.3", "DEP.4"])], ["Door", 14.4, -.4, 0, "data"]]],
  stage: ["The theatre", 130, [["Say it", 2, -.45, .9, () => next("dem", ["DEM.E", "DEM.5", "DEM.13"])], ["The slides", 2, 1.6, 7.3, () => next("slides", ["DEM.7", "DEM.10"])], ["The robot", 6.6, -.3, 3.4, () => next("rob", ["DEM.11", "DEM.A3", "DEM.12"])], ["The audience", -3, -1, -7, () => next("aud", ["DEM.9", "DEM.6"])], ["Way out, upwards", 2, -.8, -28, "bridge"]]],
  bridge: ["Inside Nigel's head", 0, [["Toll, one pound", 2.9, 0, 10.5, () => say("BRI.14", true)], ["The middle", 0, -.5, -30, () => next("bri", ["BRI.12", "BRI.7", "BRI.11"])], ["The view", 20, -1, -3, () => next("view", ["BRI.8", "BRI.10"])], ["Up again", 0, .4, 16, "orbit"]]],
  power: ["The basement", 0, [["Kettle", 2.4, -.5, 4.5, () => next("tea", ["TEA.10", "TEA.11", "TEA.14"])], ["Reactor", -10.5, .6, -5, () => next("pow", ["TEA.1", "TEA.8"])], ["Red switch", 1, -.5, -8.8, () => next("sw", ["TEA.W", "TEA.7"])], ["Service lift", 7, -.4, -5, "office"]]],
  orbit: ["The roof", 0, [["The one that's stopped", 1.75, -.4, 10, () => next("orb", ["ORB.8", "ORB.9", "ORB.10", "ORB.11"])], ["Earth", 5, -7, -2, () => next("earth", ["ORB.5", "ORB.6", "ORB.7"])], ["The gap", 0, -1.5, -8, () => next("gap", ["ORB.4", "ORB.F"])], ["A long way down", 0, -.6, -20, "power"]]],
  grass: ["Outside", 20, [["Touch grass", 0, -1.6, 2.4, () => next("grs", ["GRS.4", "GRS.5"])], ["The sky", 1.6, 2, 5, () => say("GRS.2", true)], ["Back inside", -3, -.4, -1.5, "office"]]]
}
const view = $("view"), pc = $("pano"), gl = pc.getContext("webgl", { antialias: false, alpha: false }), spots = $("spots"); let yaw = 0, pitch = 0, vy = 0, vp = 0, zoom = 1, touched = false, here, list = [], prog, U = {}, drag = null, inView = false, moved = 0
const FACE = Math.tan(47 * Math.PI / 180)
if (gl) {
  const sh = (t, s) => { const x = gl.createShader(t); gl.shaderSource(x, s); gl.compileShader(x); return x }; prog = gl.createProgram()
  gl.attachShader(prog, sh(gl.VERTEX_SHADER, "attribute vec2 p;varying vec2 v;void main(){v=p;gl_Position=vec4(p,0,1);}"))
  gl.attachShader(prog, sh(gl.FRAGMENT_SHADER, `precision highp float;varying vec2 v;uniform sampler2D t;uniform vec2 f;uniform vec4 r;
    void main(){vec3 d=vec3(v*f,1.);d.yz=vec2(d.y*r.w+d.z*r.z,d.z*r.w-d.y*r.z);d.xz=vec2(d.x*r.y+d.z*r.x,d.z*r.y-d.x*r.x);
    vec3 a=abs(d);vec2 q,c;if(a.y>a.x&&a.y>a.z){if(d.y>0.){q=vec2(d.x,-d.z)/a.y;c=vec2(1,1);}else{q=vec2(d.x,d.z)/a.y;c=vec2(2,1);}}
    else if(a.z>a.x){if(d.z>0.){q=vec2(d.x,d.y)/a.z;c=vec2(0,0);}else{q=vec2(-d.x,d.y)/a.z;c=vec2(2,0);}}else{if(d.x>0.){q=vec2(-d.z,d.y)/a.x;c=vec2(1,0);}else{q=vec2(d.z,d.y)/a.x;c=vec2(0,1);}}
    q=q/${FACE.toFixed(5)}*.5+.5;gl_FragColor=texture2D(t,vec2(c.x+q.x,c.y+1.-q.y)/vec2(3,2));}`))
  gl.linkProgram(prog); gl.useProgram(prog); gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer()); gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 3, -1, -1, 3]), gl.STATIC_DRAW); gl.enableVertexAttribArray(0); gl.bindAttribLocation(prog, 0, "p"); gl.vertexAttribPointer(gl.getAttribLocation(prog, "p"), 2, gl.FLOAT, false, 0, 0)
  for (const n of ["f", "r"]) U[n] = gl.getUniformLocation(prog, n); gl.bindTexture(gl.TEXTURE_2D, gl.createTexture()); for (const [k, x] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR]]) gl.texParameteri(gl.TEXTURE_2D, k, x)
}
const pics = {}, load = n => pics[n] ||= new Promise((ok, no) => { const i = new Image(); i.onload = () => i.decode().then(() => ok(i), () => ok(i)); i.onerror = no; i.src = `rooms/${n}.webp` })
async function go(n, line) {
  if (n === here || !gl) return; pc.classList.add("away"); spots.replaceChildren(); list = []; if (line) say(line, true); const [img] = await Promise.all([load(n), wait(here ? 300 : 0)]); here = n
  let src = img; const max = gl.getParameter(gl.MAX_TEXTURE_SIZE); if (img.width > max) { src = el("canvas", { width: max, height: max * 2 / 3 }); src.getContext("2d").drawImage(img, 0, 0, src.width, src.height) } gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGB, gl.RGB, gl.UNSIGNED_BYTE, src)
  const [, start, things] = ROOMS[n]; yaw = start * Math.PI / 180; pitch = 0; zoom = 1.35; vy = vp = 0
  list = things.map(([name, x, y, z, act, l]) => { const door = typeof act === "string", b = el("button", { className: "spot" + (door ? " door" : "") }, el("span", { textContent: name })); b.onclick = () => { if (moved > 8) return; touched = true; door ? go(act, l) : act(b) }; spots.append(b); return { b, x, y, z } })
  document.querySelectorAll("#tabs button").forEach(b => b.dataset.r === n ? b.setAttribute("aria-current", "true") : b.removeAttribute("aria-current")); draw(); pc.classList.remove("away"); const cur = $("tabs").querySelector("[aria-current]"); $("tabs").scrollTo({ left: cur.offsetLeft - 60, behavior: "smooth" })
}
for (const [k, [name]] of Object.entries(ROOMS)) $("tabs").append(el("button", { textContent: name, onclick: () => { touched = true; go(k) } })), $("tabs").lastChild.dataset.r = k
function draw() {
  if (!here) return; const w = view.clientWidth, h = view.clientHeight, d = Math.min(devicePixelRatio, 1.5); if (pc.width !== (w * d | 0) || pc.height !== (h * d | 0)) { pc.width = w * d; pc.height = h * d; gl.viewport(0, 0, pc.width, pc.height) }
  const fy = (w > h ? .72 : 1) / zoom, fx = fy * w / h, sy = Math.sin(yaw), cy = Math.cos(yaw), sp = Math.sin(pitch), cp = Math.cos(pitch); gl.uniform2f(U.f, fx, fy); gl.uniform4f(U.r, sy, cy, sp, cp); gl.drawArrays(gl.TRIANGLES, 0, 3)
  for (const s of list) { const x1 = s.x * cy - s.z * sy, z1 = s.x * sy + s.z * cy, y2 = s.y * cp - z1 * sp, z2 = s.y * sp + z1 * cp, X = x1 / z2 / fx, Y = y2 / z2 / fy, on = z2 > .05 && Math.abs(X) < 1.05 && Math.abs(Y) < 1.05, px = (X + 1) / 2 * w, py = (1 - Y) / 2 * h; s.b.style.visibility = on ? "" : "hidden"; if (on) { s.b.style.transform = `translate(${px}px,${py}px)`; s.b.dataset.x = px; s.b.dataset.y = py; s.b.classList.toggle("near", Math.abs(X) < .3 && Math.abs(Y) < .62) } }
}
function loop() {
  if (!inView) return; requestAnimationFrame(loop); if (zoom > 1.001) zoom += (1 - zoom) * .08; if (!drag) { yaw += vy; pitch += vp; vy *= .94; vp *= .94; if (!touched && !calm) yaw += .0011 } pitch = Math.max(-1.35, Math.min(1.35, pitch)); draw()
}
view.addEventListener("pointerdown", e => { if (e.target.closest(".tabs")) return; drag = { x: e.clientX, y: e.clientY }; moved = 0; touched = true; vy = vp = 0 })
addEventListener("pointermove", e => { if (!drag) return; const k = 1.55 / view.clientHeight, dx = e.clientX - drag.x, dy = e.clientY - drag.y; drag = { x: e.clientX, y: e.clientY }; moved += Math.abs(dx) + Math.abs(dy); if (moved > 60) $("how").style.opacity = 0; yaw -= vy = dx * k; pitch += vp = dy * k; vy = -vy })
for (const t of ["pointerup", "pointercancel"]) addEventListener(t, () => drag = null)
view.addEventListener("keydown", e => { const v = { ArrowLeft: [-.035, 0], ArrowRight: [.035, 0], ArrowUp: [0, .025], ArrowDown: [0, -.025] }[e.key]; if (!v || e.target.closest(".tabs")) return; e.preventDefault(); touched = true; vy += v[0]; vp += v[1] })
view.addEventListener("focusin", e => { const s = list.find(s => s.b === e.target); if (s && s.b.matches(":focus-visible")) { touched = true; yaw = Math.atan2(s.x, s.z); pitch = Math.atan2(s.y, Math.hypot(s.x, s.z)) * .6 } })
if (gl) new IntersectionObserver(([e]) => { inView = e.isIntersecting; if (inView) { here || go("office"); loop() } }, { rootMargin: "300px" }).observe(view)
else { view.style.background = "url(img/office.jpg) 50%/cover"; $("tabs").hidden = true; $("how").hidden = true }

// ---------- posters ----------
const rail = $("posters"); let pd = null; rail.querySelectorAll("button").forEach(b => { b.addEventListener("pointermove", e => { if (calm || e.pointerType === "touch") return; const r = b.getBoundingClientRect(); b.style.setProperty("--y", ((e.clientX - r.left) / r.width - .5) * 26 + "deg"); b.style.setProperty("--x", (.5 - (e.clientY - r.top) / r.height) * 18 + "deg") }); b.addEventListener("pointerleave", () => { b.style.removeProperty("--x"); b.style.removeProperty("--y") }); b.onclick = () => { if (pd?.m > 6) return; const i = b.firstChild; $("big").querySelector("img").src = i.src; $("big").querySelector("img").alt = i.alt; $("big").showModal(); once("COR.1") } })
rail.addEventListener("pointerdown", e => { if (e.pointerType === "mouse") pd = { x: e.clientX, s: rail.scrollLeft, m: 0, on: true } }); addEventListener("pointermove", e => { if (!pd?.on) return; const d = e.clientX - pd.x; pd.m = Math.max(pd.m, Math.abs(d)); if (pd.m > 6) { rail.classList.add("drag"); rail.scrollLeft = pd.s - d } }); addEventListener("pointerup", () => { if (pd) pd.on = false; rail.classList.remove("drag") })
rail.addEventListener("dragstart", e => e.preventDefault()); $("big").addEventListener("click", () => $("big").close())

// ---------- the evaluation report: the game leaves its save in this browser ----------
const E = window.ENDINGS || [], NEXT = window.UNLOCKS || [], told = new Set()
function report() {
  let got = []; try { got = (localStorage.getItem("make-no-mistakes") || "").split(",").filter(Boolean) } catch {} $("got").textContent = got.length; const up = NEXT.find(u => u[0] > got.length); $("next").replaceChildren(...up ? [`Next unlock, at ${up[0]} ${up[0] === 1 ? "ending" : "endings"}: `, el("b", { textContent: up[1] })] : ["Everything is unlocked. He's very proud, and slightly afraid."])
  $("ends").replaceChildren(...E.map(([id, title, note, hint], i) => { const won = got.includes(id), open = won || told.has(id), b = el("button", { textContent: title }); if (!open) b.setAttribute("aria-label", `Ending ${i + 1}, not reached. Reveal its name`); else b.disabled = true; b.onclick = () => { told.add(id); report(); $("ends").children[i].querySelector("p").focus?.(); if (told.size === 1) say("VOI.1", true) }
    return el("li", { className: won ? "won open" : open ? "open" : "" }, el("b", { textContent: i + 1 }), b, el("p", { textContent: open ? note : hint })) })); return got.length
}
if (!report()) seen("#ends", () => once("WEB.21"), .3); addEventListener("focus", report)

// put the right download first
const ua = navigator.userAgent, os = /Android/.test(ua) ? "android" : /iPhone|iPad/.test(ua) || (/Mac/.test(ua) && navigator.maxTouchPoints > 1) ? "ios" : /Mac/.test(ua) ? "mac" : /Win/.test(ua) ? "windows" : /Linux/.test(ua) ? "linux" : ""
document.querySelector(`.get [data-os="${os}"]`)?.classList.add("mine")
