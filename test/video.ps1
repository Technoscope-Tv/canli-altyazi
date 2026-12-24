# Gerçek tarayıcılarda video yerinin bulunup bulunmadığı
param([string]$yalniz = "")
$ErrorActionPreference = "Continue"; New-Item -ItemType Directory -Force cikti | Out-Null
$kok = (Get-Location).Path; $hata = 0
$firefoxProfil = "$env:TEMP\ffp"; New-Item -ItemType Directory -Force $firefoxProfil | Out-Null
'user_pref("browser.aboutwelcome.enabled",false);user_pref("datareporting.policy.dataSubmissionEnabled",false);user_pref("browser.shell.checkDefaultBrowser",false);user_pref("termsofuse.bypassNotification",true);' | Out-File -Encoding ascii "$firefoxProfil\user.js"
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
# Başka sekmeye geçince ve videonun önüne pencere gelince şerit gizlenmeli, geri dönünce görünmeli
Add-Type 'using System;using System.Runtime.InteropServices;public class S{[DllImport("user32.dll")]public static extern bool ShowWindow(IntPtr h,int n);[DllImport("user32.dll")]public static extern bool SetForegroundWindow(IntPtr h);[DllImport("user32.dll")]public static extern void keybd_event(byte k,byte t,int f,IntPtr e);public static void Tus(byte a,byte b){keybd_event(a,0,0,IntPtr.Zero);keybd_event(b,0,0,IntPtr.Zero);keybd_event(b,0,2,IntPtr.Zero);keybd_event(a,0,2,IntPtr.Zero);}}'
foreach ($b in $t | Where-Object { $yalniz -eq "" -or $_.ad -eq $yalniz }) { foreach ($s in "youtube","bilinmeyen") {
  $u = "file:///$($kok.Replace('\','/'))/test/"; $sayfa = if ($s -eq "youtube") { "video.html?youtube" } else { "video.webm.html" }
  "<title>Oynatıcı</title><canvas width=700 height=400 style='background:#345'></canvas>" | Out-File -Encoding utf8 test\video.webm.html
  "<title>E-posta</title><p>Bir iş</p>" | Out-File -Encoding utf8 test\bos.html
  Start-Process $b.exe -ArgumentList (& $b.a "$u$sayfa"); Start-Sleep 6
  $z = Start-Process ".\$env:EXE" -ArgumentList "--sekme","sekme.txt","21",$b.ad -PassThru; Start-Sleep 4
  Start-Process $b.exe -ArgumentList (& $b.a "${u}bos.html"); Start-Sleep 5   # yeni sekme: gizli
  $h = (Get-Process $b.ad | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1).MainWindowHandle; [S]::SetForegroundWindow($h) | Out-Null; [S]::Tus(0x11, 0x31); Start-Sleep 4   # Ctrl+1: görünür
  $f = New-Object Windows.Forms.Form -Property @{ StartPosition="Manual"; Location="0,0"; Size="1000,740"; TopMost=$true }; $f.Show(); [S]::ShowWindow($f.Handle, 5) | Out-Null; 1..30 | ForEach-Object { [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 100 }; "form $($f.Bounds) $($f.Visible)"; $f.Close(); [Windows.Forms.Application]::DoEvents()   # örtülü: gizli, sonra görünür
  $z.WaitForExit(); $r = @(Get-Content sekme.txt -Encoding utf8); Write-Host "== sekme $($b.ad) $s"; $r | Write-Host
  if ((($r | ForEach-Object { ($_ -split " ")[0] }) -join ",") -ne "gizli,görünür,gizli,görünür") { Write-Host "HATA sekme takibi"; $hata = 1 }
  Get-Process $b.ad -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep 1
} }
if ($hata) { throw "Video takibi başarısız" }
