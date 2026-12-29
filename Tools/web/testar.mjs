// Abre Builds/Web no Chrome sem janela e joga por comandos. Precisa só de Node 22+ e Chrome.
// node Tools/web/testar.mjs <pc|celular|retrato> <pastaFotos> "jogar; wait 3; shot titulo; key Enter; tap 0.5 0.6; hold ArrowRight 2"
// Também: touch x1 y1 x2 y2 segundos (dois dedos ao mesmo tempo) · eval <js>. x e y são frações da tela (0 a 1).
import http from "node:http"; import fs from "node:fs"; import path from "node:path"; import os from "node:os"; import { spawn } from "node:child_process";
const [modo = "pc", fotos = "Logs/web", passos = "jogar; wait 5; shot titulo"] = process.argv.slice(2);
const raiz = path.resolve(process.env.PASTA || "Builds/Web"), dorme = s => new Promise(r => setTimeout(r, s * 1000));
fs.mkdirSync(fotos, { recursive: true });
const tipos = { ".html": "text/html", ".css": "text/css", ".js": "application/javascript", ".wasm": "application/wasm", ".jpg": "image/jpeg", ".png": "image/png", ".ttf": "font/ttf" };
let baixado = 0;
const srv = http.createServer((q, r) => {
  let f = path.join(raiz, decodeURIComponent(q.url.split("?")[0])); if (f.endsWith(path.sep)) f += "index.html";
  if (!f.startsWith(raiz) || !fs.existsSync(f)) { console.log("404", q.url); r.writeHead(404).end(); return; }
  const br = f.endsWith(".br"), h = { "Content-Type": tipos[path.extname(br ? f.slice(0, -3) : f)] || "application/octet-stream", "Content-Length": fs.statSync(f).size };
  if (br) h["Content-Encoding"] = "br"; baixado += h["Content-Length"];
  r.writeHead(200, h); fs.createReadStream(f).pipe(r);
}).listen(0, "127.0.0.1"); await new Promise(r => srv.on("listening", r));
// SITE=https://... testa o site publicado em vez da pasta (aceita link de compartilhamento da Vercel)
const site = process.env.SITE, url = (site ? new URL("/", site).href : `http://localhost:${srv.address().port}/`) + (modo === "pc" ? "" : "?versao=celular");
const perfil = fs.mkdtempSync(path.join(os.tmpdir(), "kk-"));
const chrome = process.env.CHROME || ["C:/Program Files/Google/Chrome/Application/chrome.exe", "/opt/pw-browsers/chromium"].find(fs.existsSync);
const p = spawn(chrome, ["--headless=new", "--remote-debugging-port=0", "--user-data-dir=" + perfil, "--no-first-run", "--ignore-gpu-blocklist", ...(process.platform === "linux" ? ["--no-sandbox"] : []), "about:blank"], { stdio: ["ignore", "ignore", "pipe"] });
const ws = await new Promise(ok => { let t = ""; p.stderr.on("data", d => { t += d; const m = /ws:\/\/\S+/.exec(t); if (m) ok(m[0]); }); });
const alvos = await (await fetch(ws.replace("ws:", "http:").replace(/\/devtools.*/, "/json"))).json();
const s = new WebSocket(alvos.find(a => a.type === "page").webSocketDebuggerUrl); await new Promise(r => s.onopen = r);
let id = 0; const espera = new Map();
s.onmessage = m => { const d = JSON.parse(m.data);
  if (d.id) { espera.get(d.id)?.(d); espera.delete(d.id); }
  else if (d.method === "Runtime.consoleAPICalled" && ["error", "warning", "assert"].includes(d.params.type)) console.log("[" + d.params.type + "]", d.params.args.map(a => a.value ?? a.description).join(" ").slice(0, 600));
  else if (d.method === "Runtime.exceptionThrown") console.log("[EXCEÇÃO]", JSON.stringify(d.params.exceptionDetails).slice(0, 600)); };
const cmd = (method, params = {}) => new Promise(r => { espera.set(++id, r); s.send(JSON.stringify({ id, method, params })); });
const js = async e => (await cmd("Runtime.evaluate", { expression: e, awaitPromise: true, returnByValue: true, userGesture: true })).result?.result?.value;
const [W, H] = modo === "pc" ? [1366, 768] : modo === "celular" ? [915, 412] : [412, 915];
await cmd("Runtime.enable"); await cmd("Page.enable");
if (modo !== "pc") {
  await cmd("Emulation.setUserAgentOverride", { userAgent: "Mozilla/5.0 (Linux; Android 15; Pixel 7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Mobile Safari/537.36", platform: "Linux armv8l" });
  await cmd("Emulation.setTouchEmulationEnabled", { enabled: true, maxTouchPoints: 5 });
}
await cmd("Emulation.setDeviceMetricsOverride", { width: W, height: H, deviceScaleFactor: modo === "pc" ? 1 : 2.625, mobile: modo !== "pc" });
if (site) { await cmd("Page.navigate", { url: site }); await dorme(5); } // o link de compartilhamento deixa um cookie
await cmd("Page.navigate", { url }); await dorme(site ? 4 : 1.5);
const toque = (type, pts) => cmd("Input.dispatchTouchEvent", { type, touchPoints: pts.map(([x, y], i) => ({ x: x * W, y: y * H, id: i + 1 })) });
const codigos = { ArrowRight: 39, ArrowLeft: 37, ArrowUp: 38, ArrowDown: 40, Enter: 13, Escape: 27, Space: 32 };
const tecla = (type, k) => cmd("Input.dispatchKeyEvent", { type, code: k.length === 1 ? "Key" + k.toUpperCase() : k, key: k === "Space" ? " " : k, windowsVirtualKeyCode: codigos[k] || k.toUpperCase().charCodeAt(0) });
let falhou = false;
for (const passo of passos.split(";").map(x => x.trim()).filter(Boolean)) {
  const [c, ...a] = passo.split(/\s+/), n = a.map(Number);
  if (c === "jogar") {
    const t0 = Date.now(); await js("document.getElementById('jogar').click()");
    let r; while (!(r = await js("window.jogo ? 'ok' : (document.getElementById('aviso').hidden ? '' : document.getElementById('aviso').textContent)")) && Date.now() - t0 < 240000) await dorme(0.5);
    console.log("abriu:", r || "TEMPO ESGOTADO", ((Date.now() - t0) / 1000).toFixed(1) + " s,", (baixado / 1048576).toFixed(1) + " MB baixados"); if (r !== "ok") falhou = true;
  }
  else if (c === "recarregar") { await dorme(2); await cmd("Page.reload"); await dorme(1.5); } // depois use "jogar": o progresso tem de continuar
  else if (c === "wait") await dorme(n[0]);
  else if (c === "shot") { const d = await cmd("Page.captureScreenshot", { format: "jpeg", quality: 85 }); const f = path.join(fotos, modo + "_" + a[0] + ".jpg"); fs.writeFileSync(f, Buffer.from(d.result.data, "base64")); console.log("foto", f); }
  else if (c === "key" || c === "hold") { await tecla("keyDown", a[0]); await dorme(c === "hold" ? n[1] : 0.12); await tecla("keyUp", a[0]); await dorme(0.15); }
  else if (c === "tap") { if (modo === "pc") { for (const type of ["mousePressed", "mouseReleased"]) { await cmd("Input.dispatchMouseEvent", { type, x: n[0] * W, y: n[1] * H, button: "left", clickCount: 1 }); await dorme(0.1); } } else { await toque("touchStart", [n]); await dorme(0.12); await toque("touchEnd", []); } await dorme(0.15); }
  else if (c === "touch") { await toque("touchStart", [[n[0], n[1]]]); await dorme(0.3); await toque("touchStart", [[n[0], n[1]], [n[2], n[3]]]); await dorme(n[4]); await toque("touchEnd", []); await dorme(0.15); }
  else if (c === "eval") console.log("eval:", JSON.stringify(await js(a.join(" "))));
  else console.log("comando desconhecido:", passo);
}
console.log("quadros/s:", await js("new Promise(r=>{let n=0,t=performance.now();(function f(){n++;performance.now()-t>3000?r((n/3).toFixed(0)):requestAnimationFrame(f)})()})"), "| tela do jogo:", await js("(c=>c.width+'x'+c.height)(document.getElementById('unity-canvas'))"));
s.close(); p.kill(); srv.close(); await dorme(1); try { fs.rmSync(perfil, { recursive: true, force: true }); } catch { }
process.exit(falhou ? 1 : 0);
