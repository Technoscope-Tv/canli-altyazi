# Gerçek tarayıcılarda video yerinin bulunup bulunmadığı
param([string]$yalniz = "")
$ErrorActionPreference = "Continue"; New-Item -ItemType Directory -Force cikti | Out-Null
$kok = (Get-Location).Path; $hata = 0
$firefoxProfil = "$env:TEMP\ffp"; New-Item -ItemType Directory -Force $firefoxProfil | Out-Null
'user_pref("browser.aboutwelcome.enabled",false);user_pref("datareporting.policy.dataSubmissionEnabled",false);user_pref("browser.shell.checkDefaultBrowser",false);user_pref("browser.sessionstore.resume_from_crash",false);user_pref("browser.sessionstore.max_resumed_crashes",-1);user_pref("termsofuse.bypassNotification",true);' | Out-File -Encoding ascii "$firefoxProfil\user.js"
$t = @(
  @{ ad="chrome"; exe="C:\Program Files\Google\Chrome\Application\chrome.exe"; a={ param($u) @("--user-data-dir=$env:TEMP\crp","--no-first-run","--no-default-browser-check","--window-position=60,40","--window-size=900,650",$u) } },
  @{ ad="msedge"; exe="C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"; a={ param($u) @("--user-data-dir=$env:TEMP\edp","--no-first-run","--no-default-browser-check","--window-position=60,40","--window-size=900,650",$u) } },
  @{ ad="firefox"; exe="C:\Program Files\Mozilla Firefox\firefox.exe"; a={ param($u) @("-no-remote","-profile",$firefoxProfil,"-width","900","-height","650",$u) } }
)
# Chrome ve Edge denetimsiz <video> öğesini erişilebilirlik ağacına koymaz; o durumda pencerenin altı kullanılır
$sayfalar = foreach ($ad in "denetimli","denetimsiz","youtube") { @{ ad=$ad; u="file:///$($kok.Replace('\','/'))/test/video.html?$ad"; sart=($ad -ne "denetimsiz") } }
foreach ($b in $t | Where-Object { $yalniz -eq "" -or $_.ad -eq $yalniz }) { foreach ($s in $sayfalar) {
  $arg = & $b.a $s.u; Start-Process $b.exe -ArgumentList $arg; Start-Sleep 7
  Start-Process ".\$env:EXE" -ArgumentList "--takip","takip.txt","12",$b.ad -Wait
  $r = Get-Content takip.txt; Write-Host "== $($b.ad) $($s.ad)"; $r | Write-Host
  Start-Process ".\$env:EXE" -ArgumentList "--takip-dok","dok.txt",$b.ad -Wait; Get-Content dok.txt -Encoding utf8 | Write-Host
  Add-Type -AssemblyName System.Windows.Forms,System.Drawing
  $e = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $m = New-Object Drawing.Bitmap $e.Width,$e.Height; [Drawing.Graphics]::FromImage($m).CopyFromScreen(0,0,0,0,$m.Size); $m.Save("$kok\cikti\$($b.ad)-$($s.ad).png")
  if ($s.sart -and -not ($r | Where-Object { $_ -match "^video \d+,\d+,6[34]\d,3[56]\d" })) { Write-Host "HATA video bulunamadı"; $hata = 1 }
  Get-Process $b.ad -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep 1
} }
if ($hata) { throw "Video takibi başarısız" }
