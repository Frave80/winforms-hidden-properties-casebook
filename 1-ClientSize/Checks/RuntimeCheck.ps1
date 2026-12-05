# RuntimeCheck.ps1 - runs ClientSizeDemo.exe and measures the real window with the Windows API:
# the client area (GetClientRect = ClientSize), the outer window (GetWindowRect = Size), the label text,
# and saves a lossless PNG of the window. The program starts minimized and is shown without taking the focus.
#
# Usage:  .\RuntimeCheck.ps1 -Exe ..\ClientSizeDemo\bin\Debug\ClientSizeDemo.exe [-X 40 -Y 40] [-Png window.png]
param(
    [Parameter(Mandatory = $true)][string]$Exe,
    [int]$X = 40,
    [int]$Y = 40,
    [string]$Png = ''
)
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Text;
public static class W {
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int cx, int cy, uint f);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    public delegate bool EnumProc(IntPtr h, IntPtr p);
    [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr h, EnumProc f, IntPtr p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    public static string ChildTexts(IntPtr h) {
        var all = new StringBuilder();
        EnumChildWindows(h, (c, p) => { var s = new StringBuilder(512); GetWindowText(c, s, 512); if (s.Length > 0) all.AppendLine(s.ToString()); return true; }, IntPtr.Zero);
        return all.ToString();
    }
}
'@

$before = [W]::GetForegroundWindow()
$p = Start-Process -FilePath (Resolve-Path $Exe) -PassThru -WindowStyle Minimized
for ($i = 0; $i -lt 100 -and $p.MainWindowHandle -eq [IntPtr]::Zero; $i++) { Start-Sleep -Milliseconds 100; $p.Refresh() }
$h = $p.MainWindowHandle
[W]::ShowWindow($h, 4) | Out-Null                                   # SW_SHOWNOACTIVATE
[W]::SetWindowPos($h, [IntPtr](-1), $X, $Y, 0, 0, 0x0011) | Out-Null # topmost, no size, no activate
Start-Sleep -Milliseconds 700

$c = New-Object W+RECT; $w = New-Object W+RECT
[W]::GetClientRect($h, [ref]$c) | Out-Null
[W]::GetWindowRect($h, [ref]$w) | Out-Null
"ClientSize (GetClientRect): $($c.R - $c.L) x $($c.B - $c.T)"
"Size (GetWindowRect):       $($w.R - $w.L) x $($w.B - $w.T)"
"Label and text box text:"
[W]::ChildTexts($h)
if ($Png -ne '') {
    $bmp = New-Object System.Drawing.Bitmap ($w.R - $w.L), ($w.B - $w.T)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($w.L, $w.T, 0, 0, $bmp.Size)
    $bmp.Save($Png, [System.Drawing.Imaging.ImageFormat]::Png)
    "Saved $Png"
}
[W]::PostMessage($h, 0x0010, [IntPtr]::Zero, [IntPtr]::Zero) | Out-Null   # WM_CLOSE
$p.WaitForExit(5000) | Out-Null
"Exit code: $($p.ExitCode)"
"Foreground window unchanged: $([W]::GetForegroundWindow() -eq $before)"
