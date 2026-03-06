Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

$screenshotsDir = "C:\Users\Ernesto\Desktop\Виктория\screenshots"
if (!(Test-Path $screenshotsDir)) { New-Item -ItemType Directory -Path $screenshotsDir | Out-Null }

function Take-WindowScreenshot {
    param([string]$filename, [int]$delay = 500)
    Start-Sleep -Milliseconds $delay

    $hwnd = [System.Diagnostics.Process]::GetProcessesByName("PinkCoin") |
            Select-Object -First 1 -ExpandProperty MainWindowHandle

    if ($hwnd -eq [IntPtr]::Zero) {
        Write-Host "Window not found for $filename"
        return $false
    }

    # Bring window to front
    Add-Type @"
    using System;
    using System.Runtime.InteropServices;
    public class Win32 {
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }
    }
"@

    [Win32]::ShowWindow($hwnd, 9) | Out-Null  # SW_RESTORE
    Start-Sleep -Milliseconds 200
    [Win32]::SetForegroundWindow($hwnd) | Out-Null
    Start-Sleep -Milliseconds 300

    $rect = New-Object Win32+RECT
    [Win32]::GetWindowRect($hwnd, [ref]$rect) | Out-Null

    $width = $rect.Right - $rect.Left
    $height = $rect.Bottom - $rect.Top

    if ($width -le 0 -or $height -le 0) {
        Write-Host "Invalid window size for $filename"
        return $false
    }

    $bitmap = New-Object System.Drawing.Bitmap($width, $height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen($rect.Left, $rect.Top, 0, 0, (New-Object System.Drawing.Size($width, $height)))

    $filepath = Join-Path $screenshotsDir $filename
    $bitmap.Save($filepath, [System.Drawing.Imaging.ImageFormat]::Png)
    $graphics.Dispose()
    $bitmap.Dispose()

    Write-Host "Saved: $filename ($width x $height)"
    return $true
}

function Send-Keys {
    param([string]$keys, [int]$delay = 100)
    Start-Sleep -Milliseconds $delay
    [System.Windows.Forms.SendKeys]::SendWait($keys)
    Start-Sleep -Milliseconds 200
}

function Click-At {
    param([int]$x, [int]$y)
    Add-Type @"
    using System;
    using System.Runtime.InteropServices;
    public class MouseOps {
        [DllImport("user32.dll")] public static extern void SetCursorPos(int x, int y);
        [DllImport("user32.dll")] public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);
        public static void Click(int x, int y) {
            SetCursorPos(x, y);
            mouse_event(0x0002, 0, 0, 0, 0); // LEFTDOWN
            mouse_event(0x0004, 0, 0, 0, 0); // LEFTUP
        }
    }
"@
    [MouseOps]::Click($x, $y)
    Start-Sleep -Milliseconds 300
}

# Launch the app
Write-Host "Launching PinkCoin..."
$exe = "C:\Users\Ernesto\Desktop\Виктория\PinkCoin\bin\Release\net8.0-windows\PinkCoin.exe"
$process = Start-Process -FilePath $exe -PassThru
Start-Sleep -Seconds 4

# 1. Screenshot: Login window
Write-Host "`n=== Login Window ==="
Take-WindowScreenshot "login.png" 1000

# Type credentials and log in
# Tab to email field and type
Send-Keys "test@pinkcoin.ru" 200
Send-Keys "{TAB}" 100
Send-Keys "Test1234" 200
Start-Sleep -Milliseconds 300

# 2. Screenshot: Login with filled fields
Take-WindowScreenshot "login_filled.png" 500

# Press Enter to log in
Send-Keys "{ENTER}" 200
Start-Sleep -Seconds 3

# 3. Screenshot: Dashboard
Write-Host "`n=== Dashboard ==="
Take-WindowScreenshot "dashboard.png" 1500

Write-Host "`nDone with initial screenshots!"
Write-Host "App is running. Process ID: $($process.Id)"
