"""Launch PinkCoin and take screenshots using Python + ctypes"""
import subprocess
import time
import ctypes
import ctypes.wintypes
import os
import sys

# PIL for screenshots
try:
    from PIL import ImageGrab
    print("PIL OK")
except ImportError:
    print("Installing Pillow...")
    subprocess.run([sys.executable, "-m", "pip", "install", "Pillow", "--quiet"])
    from PIL import ImageGrab

SCREENSHOTS_DIR = r"C:\Users\Ernesto\Desktop\Виктория\screenshots"
EXE_PATH = r"C:\Users\Ernesto\Desktop\Виктория\PinkCoin\bin\Release\net8.0-windows\PinkCoin.exe"
WORK_DIR = r"C:\Users\Ernesto\Desktop\Виктория\PinkCoin\bin\Release\net8.0-windows"

os.makedirs(SCREENSHOTS_DIR, exist_ok=True)

# Win32 API
user32 = ctypes.windll.user32
kernel32 = ctypes.windll.kernel32

class RECT(ctypes.Structure):
    _fields_ = [("left", ctypes.c_long), ("top", ctypes.c_long),
                ("right", ctypes.c_long), ("bottom", ctypes.c_long)]

def find_window_by_process(proc):
    """Find the main window handle for a process"""
    import ctypes
    from ctypes import wintypes

    EnumWindows = ctypes.windll.user32.EnumWindows
    GetWindowThreadProcessId = ctypes.windll.user32.GetWindowThreadProcessId
    IsWindowVisible = ctypes.windll.user32.IsWindowVisible

    WNDENUMPROC = ctypes.WINFUNCTYPE(ctypes.c_bool, ctypes.POINTER(ctypes.c_int), ctypes.POINTER(ctypes.c_int))

    found_hwnd = [None]

    def callback(hwnd, lParam):
        pid = ctypes.wintypes.DWORD()
        GetWindowThreadProcessId(hwnd, ctypes.byref(pid))
        if pid.value == proc.pid and IsWindowVisible(hwnd):
            found_hwnd[0] = hwnd
            return False
        return True

    EnumWindows(WNDENUMPROC(callback), 0)
    return found_hwnd[0]

def take_screenshot(hwnd, filename, delay=0.5):
    """Take a screenshot of a specific window"""
    time.sleep(delay)

    # Bring to front
    user32.SetForegroundWindow(hwnd)
    time.sleep(0.3)

    # Get window rect
    rect = RECT()
    user32.GetWindowRect(hwnd, ctypes.byref(rect))

    w = rect.right - rect.left
    h = rect.bottom - rect.top
    if w <= 0 or h <= 0:
        print(f"  FAIL: invalid size {w}x{h}")
        return False

    # Capture
    img = ImageGrab.grab(bbox=(rect.left, rect.top, rect.right, rect.bottom))
    filepath = os.path.join(SCREENSHOTS_DIR, filename)
    img.save(filepath, "PNG")
    print(f"  OK: {filename} ({w}x{h})")
    return True

def send_text(text):
    """Send text using SendInput"""
    import ctypes

    INPUT_KEYBOARD = 1
    KEYEVENTF_UNICODE = 0x0004
    KEYEVENTF_KEYUP = 0x0002

    class KEYBDINPUT(ctypes.Structure):
        _fields_ = [("wVk", ctypes.c_ushort), ("wScan", ctypes.c_ushort),
                     ("dwFlags", ctypes.c_ulong), ("time", ctypes.c_ulong),
                     ("dwExtraInfo", ctypes.POINTER(ctypes.c_ulong))]

    class INPUT(ctypes.Structure):
        class _INPUT(ctypes.Union):
            _fields_ = [("ki", KEYBDINPUT)]
        _fields_ = [("type", ctypes.c_ulong), ("_input", _INPUT)]

    for char in text:
        code = ord(char)
        # Key down
        inp_down = INPUT()
        inp_down.type = INPUT_KEYBOARD
        inp_down._input.ki.wVk = 0
        inp_down._input.ki.wScan = code
        inp_down._input.ki.dwFlags = KEYEVENTF_UNICODE
        # Key up
        inp_up = INPUT()
        inp_up.type = INPUT_KEYBOARD
        inp_up._input.ki.wVk = 0
        inp_up._input.ki.wScan = code
        inp_up._input.ki.dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP

        ctypes.windll.user32.SendInput(1, ctypes.byref(inp_down), ctypes.sizeof(INPUT))
        ctypes.windll.user32.SendInput(1, ctypes.byref(inp_up), ctypes.sizeof(INPUT))
        time.sleep(0.02)

def send_key(vk_code, delay=0.05):
    """Send a virtual key press"""
    import ctypes

    INPUT_KEYBOARD = 1
    KEYEVENTF_KEYUP = 0x0002

    class KEYBDINPUT(ctypes.Structure):
        _fields_ = [("wVk", ctypes.c_ushort), ("wScan", ctypes.c_ushort),
                     ("dwFlags", ctypes.c_ulong), ("time", ctypes.c_ulong),
                     ("dwExtraInfo", ctypes.POINTER(ctypes.c_ulong))]

    class INPUT(ctypes.Structure):
        class _INPUT(ctypes.Union):
            _fields_ = [("ki", KEYBDINPUT)]
        _fields_ = [("type", ctypes.c_ulong), ("_input", _INPUT)]

    # Key down
    inp = INPUT()
    inp.type = INPUT_KEYBOARD
    inp._input.ki.wVk = vk_code
    inp._input.ki.dwFlags = 0
    ctypes.windll.user32.SendInput(1, ctypes.byref(inp), ctypes.sizeof(INPUT))
    time.sleep(delay)

    # Key up
    inp2 = INPUT()
    inp2.type = INPUT_KEYBOARD
    inp2._input.ki.wVk = vk_code
    inp2._input.ki.dwFlags = KEYEVENTF_KEYUP
    ctypes.windll.user32.SendInput(1, ctypes.byref(inp2), ctypes.sizeof(INPUT))
    time.sleep(delay)

VK_TAB = 0x09
VK_RETURN = 0x0D

# ====== MAIN ======
print("Launching PinkCoin...")
proc = subprocess.Popen([EXE_PATH], cwd=WORK_DIR)
time.sleep(5)  # Wait for app to fully load

# Find window
hwnd = find_window_by_process(proc)
if not hwnd:
    print("ERROR: Could not find PinkCoin window!")
    print(f"Process PID: {proc.pid}, alive: {proc.poll() is None}")
    sys.exit(1)

print(f"Found window: hwnd={hwnd}, PID={proc.pid}")

# 1. Login window screenshot
print("\n=== 1. Login Window ===")
take_screenshot(hwnd, "login.png", delay=1)

# Fill login form
time.sleep(0.5)
user32.SetForegroundWindow(hwnd)
time.sleep(0.3)

# Click in the window center area to ensure focus
rect = RECT()
user32.GetWindowRect(hwnd, ctypes.byref(rect))
cx = (rect.left + rect.right) // 2
cy = (rect.top + rect.bottom) // 2

# Type email
send_text("test@pinkcoin.ru")
time.sleep(0.2)
send_key(VK_TAB)
time.sleep(0.2)

# Type password
send_text("Test1234")
time.sleep(0.3)

# Press Enter to login
send_key(VK_RETURN)
time.sleep(4)  # Wait for login and main window to load

# Find main window (might be a new window)
hwnd2 = find_window_by_process(proc)
if hwnd2 and hwnd2 != hwnd:
    hwnd = hwnd2
    print(f"New main window: hwnd={hwnd}")

# 2. Dashboard
print("\n=== 2. Dashboard ===")
take_screenshot(hwnd, "dashboard.png", delay=2)

# Now we need to navigate using the sidebar
# The sidebar buttons are on the left. We'll click them by position.
# First, get window rect
user32.GetWindowRect(hwnd, ctypes.byref(rect))
win_left = rect.left
win_top = rect.top
win_w = rect.right - rect.left
win_h = rect.bottom - rect.top

# Sidebar is approximately at x=100 from left edge
# Navigation buttons are spaced vertically
# Typical WPF sidebar: about 200px wide, buttons at ~50px intervals
sidebar_x = win_left + 100  # Center of sidebar

# Estimate button positions (from top of window):
# Dashboard ~150, Accounts ~210, Transactions ~270, Transfers ~330,
# Categories ~390, Budgets ~450, Recurring ~510, Notifications ~570,
# Reports ~630, Settings ~690
nav_positions = {
    'dashboard':     win_top + 150,
    'accounts':      win_top + 210,
    'transactions':  win_top + 270,
    'transfers':     win_top + 330,
    'categories':    win_top + 390,
    'budgets':       win_top + 450,
    'recurring':     win_top + 510,
    'notifications': win_top + 570,
    'reports':       win_top + 630,
    'settings':      win_top + 690,
}

def click_nav(name):
    """Click a navigation button"""
    y = nav_positions.get(name)
    if y:
        user32.SetCursorPos(sidebar_x, y)
        time.sleep(0.1)
        # Left click
        user32.mouse_event(0x0002, 0, 0, 0, 0)  # MOUSEEVENTF_LEFTDOWN
        user32.mouse_event(0x0004, 0, 0, 0, 0)  # MOUSEEVENTF_LEFTUP
        time.sleep(1.5)

# 3. Accounts
print("\n=== 3. Accounts ===")
click_nav('accounts')
take_screenshot(hwnd, "accounts.png")

# 4. Transactions
print("\n=== 4. Transactions ===")
click_nav('transactions')
take_screenshot(hwnd, "transactions.png")

# 5. Transfers
print("\n=== 5. Transfers ===")
click_nav('transfers')
take_screenshot(hwnd, "transfers.png")

# 6. Categories
print("\n=== 6. Categories ===")
click_nav('categories')
take_screenshot(hwnd, "categories.png")

# 7. Budgets
print("\n=== 7. Budgets ===")
click_nav('budgets')
take_screenshot(hwnd, "budgets.png")

# 8. Recurring
print("\n=== 8. Recurring ===")
click_nav('recurring')
take_screenshot(hwnd, "recurring.png")

# 9. Notifications
print("\n=== 9. Notifications ===")
click_nav('notifications')
take_screenshot(hwnd, "notifications.png")

# 10. Reports
print("\n=== 10. Reports ===")
click_nav('reports')
take_screenshot(hwnd, "reports.png")

# 11. Settings
print("\n=== 11. Settings ===")
click_nav('settings')
take_screenshot(hwnd, "settings.png")

# Done - kill the app
print("\n=== Cleanup ===")
proc.terminate()
time.sleep(1)
print("PinkCoin terminated.")

# List screenshots
print("\n=== Screenshots taken ===")
for f in sorted(os.listdir(SCREENSHOTS_DIR)):
    if f.endswith('.png'):
        size = os.path.getsize(os.path.join(SCREENSHOTS_DIR, f))
        print(f"  {f}: {size//1024} KB")
