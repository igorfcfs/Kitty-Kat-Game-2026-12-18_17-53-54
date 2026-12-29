// Página do Kitty Kat: a mesma para computador e celular.
(function () {
  "use strict";
  var $ = function (id) { return document.getElementById(id); };
  var ua = navigator.userAgent;
  var android = /Android/i.test(ua);
  // o iPad se apresenta como Mac; só ele tem "Macintosh" com tela de toque
  var ios = /iPhone|iPad|iPod/i.test(ua) || (/Macintosh/.test(ua) && navigator.maxTouchPoints > 1);
  var celular = android || ios;
  var raiz = document.documentElement;
  var podeTelaCheia = !!(raiz.requestFullscreen || raiz.webkitRequestFullscreen); // o iPhone não tem
  var jogo = null, comecou = false;

  if (celular) document.body.classList.add("celular");
  $("dica").textContent = celular
    ? (ios && !navigator.standalone ? "Para jogar em tela cheia: Compartilhar, depois Adicionar à Tela de Início." : "Os botões aparecem na tela. Jogue com o celular deitado.")
    : "Setas ou A/D andam, Espaço pula, J soca, K chuta.";
  if (APK && !ios) {
    $("apk").href = APK.url;
    if (APK.url.indexOf("://") < 0) $("apk").setAttribute("download", "KittyKat.apk");
    $("apk").textContent = "Baixar para Android" + (APK.mb ? " (" + APK.mb + " MB)" : "");
    $("apk").hidden = false;
  }

  // guarda os sons do jogo para calar quando a aba some e religar no toque (o iPhone corta o som sozinho)
  var sons = [];
  ["AudioContext", "webkitAudioContext"].forEach(function (n) {
    var Original = window[n];
    if (!Original) return;
    window[n] = new Proxy(Original, { construct: function (C, args) { var c = Reflect.construct(C, args); sons.push(c); return c; } });
  });
  function religarSom() { sons.forEach(function (c) { if (c.state !== "running" && c.state !== "closed" && !document.hidden) c.resume().catch(function () { }); }); }
  document.addEventListener("visibilitychange", function () {
    if (document.hidden) sons.forEach(function (c) { if (c.state === "running") c.suspend().catch(function () { }); });
    else religarSom();
  });
  ["pointerup", "touchend", "keydown"].forEach(function (e) { window.addEventListener(e, religarSom, true); });

  function emTelaCheia() { return !!(document.fullscreenElement || document.webkitFullscreenElement); }
  function telaCheia() {
    if (!podeTelaCheia || emTelaCheia()) return;
    try {
      var p = raiz.requestFullscreen ? raiz.requestFullscreen({ navigationUI: "hide" }) : raiz.webkitRequestFullscreen();
      Promise.resolve(p).then(function () {
        if (celular && screen.orientation && screen.orientation.lock) return screen.orientation.lock("landscape");
      }).catch(function () { }); // recusado: segue na janela, com o aviso de virar o celular
    } catch (e) { }
  }
  function botaoTelaCheia() { $("tela-cheia").hidden = !(jogo && podeTelaCheia && !emTelaCheia()); }
  document.addEventListener("fullscreenchange", botaoTelaCheia);
  document.addEventListener("webkitfullscreenchange", botaoTelaCheia);
  // no computador o botão só aparece quando o mouse se mexe
  var sumir;
  function mostrarBotao() {
    $("tela-cheia").classList.remove("parado");
    clearTimeout(sumir);
    if (!celular) sumir = setTimeout(function () { $("tela-cheia").classList.add("parado"); }, 2500);
  }
  window.addEventListener("mousemove", mostrarBotao, true);
  $("tela-cheia").addEventListener("click", function () { telaCheia(); $("unity-canvas").focus(); });

  function erro(msg) {
    $("carga").hidden = true;
    $("aviso").textContent = msg;
    $("aviso").hidden = false;
    $("entrada").hidden = false;
    $("entrada").classList.remove("saindo");
    document.body.classList.remove("jogando");
    $("jogar").textContent = "Tentar de novo";
    $("jogar").onclick = function () { location.reload(); };
    $("acoes").hidden = false;
  }

  function escolher() {
    var gl = document.createElement("canvas").getContext("webgl2");
    if (!gl) return null;
    var astc = !!gl.getExtension("WEBGL_compressed_texture_astc");
    // computador lê DXT; celular lê ASTC. Quem lê os dois (Mac novo) fica com a de computador.
    var dxt = !!gl.getExtension("WEBGL_compressed_texture_s3tc");
    var perder = gl.getExtension("WEBGL_lose_context");
    if (perder) perder.loseContext();
    var pedida = /[?&]versao=(pc|celular)/.exec(location.search); // só para testes
    if (pedida) return pedida[1] === "celular" && CELULAR ? CELULAR : PC;
    return CELULAR && astc && (celular || !dxt) ? CELULAR : PC;
  }

  function comecar() {
    if (comecou) return;
    comecou = true;
    if (celular) telaCheia(); // precisa ser dentro do toque
    var v = escolher();
    if (!v) { erro("Este navegador não tem WebGL 2, que o jogo precisa. Atualize o navegador ou use o Chrome."); return; }
    $("acoes").hidden = true;
    $("carga").hidden = false;
    document.body.classList.add("jogando");

    var tela = $("unity-canvas");
    // celulares têm 3 pontos por pixel: desenhar todos só esquenta o aparelho
    var menorLado = Math.min(window.innerWidth, window.innerHeight);
    var densidade = Math.min(window.devicePixelRatio || 1, Math.max(1, (celular ? 810 : 1440) / menorLado));
    var s = document.createElement("script");
    s.src = v.pasta + "/" + v.loader;
    s.onerror = function () { erro("Não consegui baixar o jogo. Confira a internet e tente de novo."); };
    s.onload = function () {
      createUnityInstance(tela, {
        dataUrl: v.pasta + "/" + v.data,
        frameworkUrl: v.pasta + "/" + v.framework,
        codeUrl: v.pasta + "/" + v.code,
        streamingAssetsUrl: "StreamingAssets",
        companyName: PRODUTO.companyName, productName: PRODUTO.productName, productVersion: PRODUTO.productVersion,
        matchWebGLToCanvasSize: true,
        autoSyncPersistentDataPath: true, // progresso salvo no navegador
        devicePixelRatio: densidade,
        showBanner: function (msg, tipo) { if (tipo === "error") erro("O jogo parou: " + msg); else console.warn(msg); }
      }, function (p) {
        var n = Math.round(p * 100);
        $("barra").style.transform = "scaleX(" + p + ")";
        $("trilho").setAttribute("aria-valuenow", n);
        $("texto-carga").textContent = p < 0.9 ? "Carregando… " + n + "%" : "Quase lá…";
      }).then(function (u) {
        jogo = window.jogo = u;
        $("entrada").classList.add("saindo");
        setTimeout(function () { $("entrada").hidden = true; }, 400);
        botaoTelaCheia();
        mostrarBotao();
        tela.focus();
      }).catch(function (e) { erro("O jogo não abriu: " + e); });
    };
    document.body.appendChild(s);
  }

  $("jogar").onclick = comecar;
  // segurar o dedo não pode abrir menu nem lupa por cima dos botões
  document.addEventListener("contextmenu", function (e) { if (comecou) e.preventDefault(); });
  document.addEventListener("gesturestart", function (e) { e.preventDefault(); });
})();
