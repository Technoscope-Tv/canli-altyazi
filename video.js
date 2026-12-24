// Program içindeki video penceresine yüklenir. rol "on": aynı videoyu birkaç saniye önden, sessizce oynatıp sesini programa verir.
// rol "asil": izlenen video; yalnız nerede olduğunu bildirir. Program ikisine de "oynat", "dur", "git" der.
(function (rol) {
  if (window.top !== window || window.__tca) return;
  var yolla = window.chrome && chrome.webview ? function (o) { chrome.webview.postMessage(JSON.stringify(o)); } : window.__yolla;
  var v = null, ctx = null, tut = null;
  function reklam() { return !!document.querySelector(".html5-video-player.ad-showing"); }
  function bul() {
    var e = null, b = -1;
    document.querySelectorAll("video").forEach(function (x) { var k = x.getBoundingClientRect(), a = k.width * k.height + (x.currentSrc ? 1 : 0); if (a > b) { b = a; e = x; } });
    return e;
  }
  function dinle() {
    ctx = new AudioContext({ sampleRate: 16000 });
    var p = ctx.createScriptProcessor(2048, 1, 1);
    p.onaudioprocess = function (e) {
      if (v.paused || v.seeking || v.readyState < 3 || reklam()) return;
      var g = e.inputBuffer.getChannelData(0), s = "", i, n;
      for (i = 0; i < g.length; i++) { n = Math.max(-32768, Math.min(32767, Math.round(g[i] * 32767))); s += String.fromCharCode(n & 255, (n >> 8) & 255); }
      yolla({ t: "ses", an: v.currentTime, b: btoa(s) });
    };
    ctx.createMediaElementSource(v).connect(p); p.connect(ctx.destination); tut = p; // p yalnız sessizlik verir
  }
  function bildir(olay) { if (v) yolla({ t: "yer", olay: olay || "", an: v.currentTime, sure: isFinite(v.duration) ? v.duration : -1, dur: v.paused, hazir: v.readyState, ara: v.seeking, hiz: v.playbackRate, reklam: reklam(), url: location.href }); }
  function bak() {
    var y = bul();
    if (y && y !== v) {
      v = y; ["play", "pause", "seeking", "seeked", "ended", "waiting", "playing", "ratechange"].forEach(function (o) { v.addEventListener(o, function () { bildir(o); }); });
      if (rol == "on") try { dinle(); } catch (x) { yolla({ t: "hata", m: String(x) }); }
      bildir("bulundu");
    }
    bildir();
  }
  window.__tca = { oynat: function () { if (ctx) ctx.resume(); if (v) v.play().catch(function (x) { yolla({ t: "hata", m: String(x) }); }); }, dur: function () { if (v) v.pause(); }, git: function (s) { if (v) v.currentTime = s; }, hiz: function (h) { if (v) v.playbackRate = h; } };
  setInterval(bak, 100);
})(ROL);
