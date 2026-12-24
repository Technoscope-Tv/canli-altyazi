// Öndeki kopya HIZ kat hızlı, perdesi düzeltilmeden oynar ve HIZ x 16 kHz ile örneklenir: gelen örnekler asıl sesin 16 kHz örnekleridir, ses bozulmaz.
// Program içindeki video penceresine yüklenir. rol "on": aynı videoyu birkaç saniye önden, sessizce oynatıp sesini programa verir.
// rol "asil": izlenen video; yalnız nerede olduğunu bildirir. Program ikisine de "oynat", "dur", "git" der.
(function (rol) {
  if (window.top !== window || window.__tca) return;
  var yolla = window.chrome && chrome.webview ? function (o) { chrome.webview.postMessage(JSON.stringify(o)); } : window.__yolla;
  var HIZ = 3, v = null, ctx = null, tut = null;
  function reklam() { return !!document.querySelector(".html5-video-player.ad-showing"); }
  function bul() {
    // YouTube'un ana sayfasındaki küçük önizlemeler izlenen video değildir
    if (/(^|\.)youtube\.com$/.test(location.hostname) && !/^\/(watch|shorts|embed|live)/.test(location.pathname)) return null;
    var e = null, b = -1;
    document.querySelectorAll("video").forEach(function (x) { var k = x.getBoundingClientRect(), a = k.width * k.height + (x.currentSrc ? 1 : 0); if (a > b) { b = a; e = x; } });
    return e;
  }
  function dinle() {
    ctx = new AudioContext({ sampleRate: 16000 * HIZ });
    var p = ctx.createScriptProcessor(4096, 1, 1);
    p.onaudioprocess = function (e) {
      if (v.paused || v.seeking || v.readyState < 3 || reklam()) return;
      var g = e.inputBuffer.getChannelData(0), s = "", i, n, k = 32767 / Math.max(0.05, v.volume); // ses düzeyi kısılmışsa geri açılır
      for (i = 0; i < g.length; i++) { n = Math.max(-32768, Math.min(32767, Math.round(g[i] * k))); s += String.fromCharCode(n & 255, (n >> 8) & 255); }
      yolla({ t: "ses", an: v.currentTime, b: btoa(s) });
    };
    ctx.createMediaElementSource(v).connect(p); p.connect(ctx.destination); tut = p; // p yalnız sessizlik verir
  }
  // Videonun sayfadaki yeri, ekran pikseliyle: şerit buraya oturur
  function kutu() { var k = v.getBoundingClientRect(), o = window.devicePixelRatio; return [k.left * o, k.top * o, k.width * o, k.height * o].map(Math.round); }
  function bildir(olay) { if (v) yolla({ t: "yer", kutu: kutu(), olay: olay || "", an: v.currentTime, sure: isFinite(v.duration) ? v.duration : -1, dur: v.paused || v.ended, hazir: v.readyState, ara: v.seeking, hiz: v.playbackRate, reklam: reklam(), url: location.href }); }
  // Sona gelince durur: sıradaki videoya geçmesin
  function hizla() {
    if (rol != "on" || !v || reklam()) return;
    v.preservesPitch = false; if (v.playbackRate != HIZ) v.playbackRate = HIZ;
    if (v.muted) v.muted = false; if (v.volume < 0.05) v.volume = 0.05;
    if (!v.paused && isFinite(v.duration) && v.duration > 0 && v.currentTime > v.duration - 0.35) v.pause();
  }
  function bak() {
    var y = bul(); if (!y) { v = null; yolla({ t: "yok", url: location.href }); return; }
    if (y && y !== v) {
      v = y; ["play", "pause", "seeking", "seeked", "ended", "waiting", "playing", "ratechange"].forEach(function (o) { v.addEventListener(o, function () { bildir(o); }); });
      if (rol == "on") try { dinle(); } catch (x) { yolla({ t: "hata", m: String(x) }); }
      bildir("bulundu");
    }
    hizla(); bildir();
  }
  window.__tca = { oynat: function () { if (ctx) ctx.resume(); hizla(); if (v) v.play().catch(function (x) { yolla({ t: "hata", m: String(x) }); }); }, dur: function () { if (v) v.pause(); }, git: function (s) { if (v) v.currentTime = s; } };
  setInterval(bak, 100);
})(ROL);
