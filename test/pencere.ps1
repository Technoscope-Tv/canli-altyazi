# Gerçek pencerede: videoyu takip eden şerit ve kapatırken sorulan "Güncelle" sorusu. Sonuç resimlerine bakılır.
$ErrorActionPreference = "Continue"; New-Item -ItemType Directory -Force cikti | Out-Null
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
Add-Type 'using System;using System.Runtime.InteropServices;public class W{[DllImport("user32.dll")]public static extern bool SetProcessDPIAware();[DllImport("user32.dll")]public static extern bool SetCursorPos(int x,int y);[DllImport("user32.dll")]public static extern void mouse_event(int f,int x,int y,int d,IntPtr e);[DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out R r);[DllImport("user32.dll")]public static extern bool MoveWindow(IntPtr h,int x,int y,int w,int b,bool c);[DllImport("user32.dll")]public static extern bool PostMessage(IntPtr h,int m,IntPtr w,IntPtr l);public struct R{public int X,Y,X2,Y2;}}'
[W]::SetProcessDPIAware() | Out-Null
function Resim($ad) { $b = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $r = New-Object Drawing.Bitmap $b.Width,$b.Height; [Drawing.Graphics]::FromImage($r).CopyFromScreen(0,0,0,0,$r.Size); $r.Save("$pwd\cikti\$ad.png") }
function Tikla($x,$y) { [W]::SetCursorPos($x,$y) | Out-Null; Start-Sleep -Milliseconds 150; [W]::mouse_event(2,0,0,0,0); [W]::mouse_event(4,0,0,0,0); Start-Sleep 1 }
$k = "$env:APPDATA\Technoscope"; New-Item -ItemType Directory -Force $k | Out-Null
"AYAR|dil|tr`nAYAR|tema|koyu`nN|takip|1`nN|orijinal|1`nN|kayit|Teams`n" | Out-File -Encoding utf8 "$k\CanliAltyazi.txt"
"KAYIT|Teams`nN|opaklik|10`n" | Out-File -Encoding utf8 "$k\CanliAltyazi-Kayitlar.txt"
$c = Start-Process "C:\Program Files\Google\Chrome\Application\chrome.exe" -PassThru -ArgumentList "--user-data-dir=$env:TEMP\crw","--no-first-run","--no-default-browser-check","--window-position=10,10","--window-size=800,700","file:///$("$pwd".Replace('\','/'))/test/video.html?youtube"
Start-Sleep 5
$p = Start-Process ".\$env:EXE" -PassThru; Start-Sleep 5; $p.Refresh()
$ana = $p.MainWindowHandle; $r = New-Object W+R; [W]::GetWindowRect($p.MainWindowHandle,[ref]$r) | Out-Null; "pencere $($r.X),$($r.Y),$($r.X2),$($r.Y2)"
[W]::MoveWindow($ana, 640, 60, $r.X2 - $r.X, $r.Y2 - $r.Y, $true) | Out-Null; Start-Sleep 1; Tikla 820 232; Start-Sleep 3; Resim "takip-1"
"yanıt veriyor: $($p.Responding)"
$c = Get-Process chrome | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
[W]::MoveWindow($c.MainWindowHandle, 200, 100, 760, 640, $true) | Out-Null; Start-Sleep 2; Resim "takip-2"
Get-Process chrome | Stop-Process -Force; Start-Sleep 1
[W]::PostMessage($ana, 0x112, 0xF060, 0) | Out-Null; # X düğmesi
 Start-Sleep 2; Resim "kapat"
$p.Refresh(); $kapandi = $p.HasExited; if (-not $kapandi) { Stop-Process $p }
Get-Content "$k\CanliAltyazi-hata.txt" -ErrorAction SilentlyContinue | Select-Object -First 25
if ($kapandi) { throw "Kapatırken sorulmadı" }
if ((Test-Path "$k\CanliAltyazi-hata.txt")) { throw "Programda beklenmeyen hata penceresi" }
