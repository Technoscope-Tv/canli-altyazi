# Gerçek pencerede: videoyu takip eden şerit ve kapatırken sorulan "Güncelle" sorusu. Sonuç resimlerine bakılır.
$ErrorActionPreference = "Continue"; New-Item -ItemType Directory -Force cikti | Out-Null
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
Add-Type 'using System;using System.Runtime.InteropServices;public class W{[DllImport("user32.dll")]public static extern bool SetProcessDPIAware();[DllImport("user32.dll")]public static extern bool SetCursorPos(int x,int y);[DllImport("user32.dll")]public static extern void mouse_event(int f,int x,int y,int d,IntPtr e);[DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out R r);[DllImport("user32.dll")]public static extern bool MoveWindow(IntPtr h,int x,int y,int w,int b,bool c);[DllImport("user32.dll")]public static extern bool SetForegroundWindow(IntPtr h);public struct R{public int X,Y,X2,Y2;}}'
[W]::SetProcessDPIAware() | Out-Null
function Resim($ad) { $b = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $r = New-Object Drawing.Bitmap $b.Width,$b.Height; [Drawing.Graphics]::FromImage($r).CopyFromScreen(0,0,0,0,$r.Size); $r.Save("$pwd\cikti\$ad.png") }
function Tikla($x,$y) { [W]::SetCursorPos($x,$y) | Out-Null; Start-Sleep -Milliseconds 150; [W]::mouse_event(2,0,0,0,0); [W]::mouse_event(4,0,0,0,0); Start-Sleep 1 }
$k = "$env:APPDATA\Technoscope"; New-Item -ItemType Directory -Force $k | Out-Null
"AYAR|dil|tr`nAYAR|tema|koyu`nN|takip|1`nN|orijinal|1`nN|kayit|Teams`n" | Out-File -Encoding utf8 "$k\CanliAltyazi.txt"
"KAYIT|Teams`nN|opak|10`n" | Out-File -Encoding utf8 "$k\CanliAltyazi-Kayitlar.txt"
$c = Start-Process "C:\Program Files\Google\Chrome\Application\chrome.exe" -PassThru -ArgumentList "--user-data-dir=$env:TEMP\crw","--no-first-run","--no-default-browser-check","--window-position=10,10","--window-size=800,700","file:///$("$pwd".Replace('\','/'))/test/video.html?youtube"
Start-Sleep 5
$p = Start-Process ".\$env:EXE" -PassThru; Start-Sleep 5; $p.Refresh()
$r = New-Object W+R; [W]::GetWindowRect($p.MainWindowHandle,[ref]$r) | Out-Null; "pencere $($r.X),$($r.Y),$($r.X2),$($r.Y2)"
Tikla ($r.X + 180) ($r.Y + 172)
[W]::MoveWindow($p.MainWindowHandle, 640, 60, $r.X2 - $r.X, $r.Y2 - $r.Y, $true) | Out-Null; Start-Sleep 4; Resim "takip-1"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
$ko = New-Object Windows.Automation.PropertyCondition([Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
$pen = @([Windows.Automation.AutomationElement]::RootElement.FindAll("Children", $ko) | ForEach-Object { "$($_.Current.Name) $($_.Current.BoundingRectangle)" }); $pen
$hata = ($pen -join " ") -match "exception"
$c = Get-Process chrome | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
[W]::SetForegroundWindow($c.MainWindowHandle) | Out-Null
[W]::MoveWindow($c.MainWindowHandle, 200, 100, 760, 640, $true) | Out-Null; Start-Sleep 2; Resim "takip-2"
Get-Process chrome | Stop-Process -Force; Start-Sleep 1
$p.CloseMainWindow() | Out-Null; Start-Sleep 2; Resim "kapat"
$p.Refresh(); $kapandi = $p.HasExited; if (-not $kapandi) { Stop-Process $p }
if ($kapandi) { throw "Kapatırken sorulmadı" }
if ($hata) { throw "Programda beklenmeyen hata penceresi" }
