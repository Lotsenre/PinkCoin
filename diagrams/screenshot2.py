"""Take PinkCoin screenshots using pywinauto for proper WPF automation"""
import subprocess
import time
import os
import sys

from pywinauto import Application, Desktop
from pywinauto.keyboard import send_keys
from PIL import ImageGrab
import ctypes

SCREENSHOTS_DIR = r"C:\Users\Ernesto\Desktop\Виктория\screenshots"
EXE_PATH = r"C:\Users\Ernesto\Desktop\Виктория\PinkCoin\bin\Release\net8.0-windows\PinkCoin.exe"
WORK_DIR = r"C:\Users\Ernesto\Desktop\Виктория\PinkCoin\bin\Release\net8.0-windows"

os.makedirs(SCREENSHOTS_DIR, exist_ok=True)

user32 = ctypes.windll.user32

class RECT(ctypes.Structure):
    _fields_ = [("left", ctypes.c_long), ("top", ctypes.c_long),
                ("right", ctypes.c_long), ("bottom", ctypes.c_long)]

def screenshot_window(hwnd, filename):
    """Capture a specific window by handle"""
    user32.SetForegroundWindow(hwnd)
    time.sleep(0.5)

    rect = RECT()
    user32.GetWindowRect(hwnd, ctypes.byref(rect))

    # Add small border crop to avoid window shadow
    img = ImageGrab.grab(bbox=(rect.left + 1, rect.top + 1, rect.right - 1, rect.bottom - 1))
    filepath = os.path.join(SCREENSHOTS_DIR, filename)
    img.save(filepath, "PNG")
    size = os.path.getsize(filepath)
    print(f"  Saved: {filename} ({img.width}x{img.height}, {size//1024} KB)")
    return True

# Kill existing
os.system("taskkill /F /IM PinkCoin.exe >nul 2>&1")
time.sleep(1)

# Clean old screenshots
for f in os.listdir(SCREENSHOTS_DIR):
    if f.endswith('.png'):
        os.remove(os.path.join(SCREENSHOTS_DIR, f))

# Launch app
print("Launching PinkCoin...")
app = Application(backend='uia').start(EXE_PATH, work_dir=WORK_DIR)
time.sleep(5)

# Connect to the login window
try:
    login_win = app.window(title_re=".*Вход.*|.*PinkCoin.*|.*Login.*")
    login_win.wait('visible', timeout=10)
    print(f"Login window found: {login_win.window_text()}")
except Exception as e:
    print(f"Trying to connect differently... {e}")
    app = Application(backend='uia').connect(path=EXE_PATH)
    login_win = app.top_window()
    print(f"Connected to: {login_win.window_text()}")

# 1. Screenshot: Login window (empty)
print("\n=== 1. Login (empty) ===")
login_win.set_focus()
time.sleep(0.5)
screenshot_window(login_win.handle, "login.png")

# Find email and password fields
print("Looking for input fields...")
try:
    # Try to find TextBox controls
    all_edits = login_win.descendants(control_type="Edit")
    print(f"  Found {len(all_edits)} Edit controls")
    for i, ed in enumerate(all_edits):
        print(f"    Edit[{i}]: '{ed.window_text()}' name='{ed.element_info.name}'")

    if len(all_edits) >= 2:
        email_field = all_edits[0]
        password_field = all_edits[1]
    else:
        # Try TextBox
        all_textboxes = login_win.descendants(control_type="Text")
        print(f"  Found {len(all_textboxes)} Text controls")
        # Fallback: click by coords
        email_field = None
        password_field = None
except Exception as e:
    print(f"  Error finding fields: {e}")
    email_field = None
    password_field = None

# Type credentials
if email_field and password_field:
    print("Filling login form via automation...")
    email_field.click_input()
    time.sleep(0.3)
    email_field.type_keys("test@pinkcoin.ru", with_spaces=True)
    time.sleep(0.2)

    password_field.click_input()
    time.sleep(0.3)
    password_field.type_keys("Test1234", with_spaces=True)
    time.sleep(0.2)
else:
    print("Filling login form via coordinates...")
    login_win.set_focus()
    time.sleep(0.3)
    # Get window rect
    r = login_win.rectangle()
    cx = (r.left + r.right) // 2
    # Email field - roughly in the center, slightly above middle
    email_y = r.top + int((r.bottom - r.top) * 0.48)
    password_y = r.top + int((r.bottom - r.top) * 0.58)

    from pywinauto import mouse
    mouse.click(coords=(cx, email_y))
    time.sleep(0.3)
    send_keys("test@pinkcoin.ru")
    time.sleep(0.2)

    mouse.click(coords=(cx, password_y))
    time.sleep(0.3)
    send_keys("Test1234")
    time.sleep(0.2)

# Find and click login button
print("Clicking login button...")
try:
    buttons = login_win.descendants(control_type="Button")
    print(f"  Found {len(buttons)} buttons")
    for b in buttons:
        print(f"    Button: '{b.window_text()}'")

    login_btn = None
    for b in buttons:
        txt = b.window_text().lower()
        if 'войти' in txt or 'login' in txt or 'вход' in txt:
            login_btn = b
            break

    if login_btn:
        login_btn.click_input()
    else:
        # Press Enter
        send_keys("{ENTER}")
except Exception as e:
    print(f"  Button error: {e}, pressing Enter")
    send_keys("{ENTER}")

time.sleep(4)  # Wait for main window

# Find main window
print("\nLooking for main window...")
try:
    main_win = app.window(title_re=".*PinkCoin.*|.*Главная.*|.*Main.*")
    main_win.wait('visible', timeout=10)
    print(f"Main window found: {main_win.window_text()}")
except Exception as e:
    print(f"Trying top window... {e}")
    main_win = app.top_window()
    print(f"Top window: {main_win.window_text()}")

# Check if we're still on login (login failed)
if 'Вход' in main_win.window_text() or 'Login' in main_win.window_text():
    print("\n*** LOGIN MIGHT HAVE FAILED - still on login window ***")
    print("Attempting re-login with click coordinates...")
    # Try harder with direct coordinate clicking
    r = main_win.rectangle()
    cx = (r.left + r.right) // 2

    # Clear and retype email
    from pywinauto import mouse
    email_y = r.top + int((r.bottom - r.top) * 0.48)
    mouse.click(coords=(cx, email_y))
    time.sleep(0.2)
    send_keys("^a")  # Select all
    time.sleep(0.1)
    send_keys("test@pinkcoin.ru")
    time.sleep(0.3)

    send_keys("{TAB}")
    time.sleep(0.2)
    send_keys("Test1234")
    time.sleep(0.3)
    send_keys("{ENTER}")
    time.sleep(5)

    main_win = app.top_window()
    print(f"After retry - window: {main_win.window_text()}")

main_hwnd = main_win.handle

# 2. Dashboard screenshot
print("\n=== 2. Dashboard ===")
time.sleep(1)
screenshot_window(main_hwnd, "dashboard.png")

# Find sidebar navigation buttons
print("\nLooking for navigation buttons...")
try:
    all_buttons = main_win.descendants(control_type="Button")
    nav_buttons = {}
    for b in all_buttons:
        txt = b.window_text().strip()
        if txt:
            name_lower = txt.lower()
            if any(k in name_lower for k in ['счет', 'account', 'транзакц', 'transac',
                    'перевод', 'transfer', 'категор', 'categor', 'бюджет', 'budget',
                    'повтор', 'recurr', 'уведомл', 'notif', 'отчёт', 'отчет', 'report',
                    'настрой', 'setting', 'дашборд', 'dashboard', 'главная']):
                nav_buttons[txt] = b
                print(f"    Nav: '{txt}'")
except Exception as e:
    print(f"  Error: {e}")
    nav_buttons = {}

# Navigation mapping
nav_mapping = {
    'accounts':      ['Счета', 'Accounts', 'счета'],
    'transactions':  ['Транзакции', 'Transactions', 'транзакции'],
    'transfers':     ['Переводы', 'Transfers', 'переводы'],
    'categories':    ['Категории', 'Categories', 'категории'],
    'budgets':       ['Бюджеты', 'Budgets', 'бюджеты', 'Бюджет'],
    'recurring':     ['Повторяющиеся', 'Recurring', 'повторяющиеся', 'Автоплатежи'],
    'notifications': ['Уведомления', 'Notifications', 'уведомления'],
    'reports':       ['Отчёты', 'Отчеты', 'Reports', 'отчёты'],
    'settings':      ['Настройки', 'Settings', 'настройки'],
}

def click_nav(page_name):
    """Click navigation button for a page"""
    candidates = nav_mapping.get(page_name, [])
    for txt, btn in nav_buttons.items():
        for c in candidates:
            if c.lower() in txt.lower():
                try:
                    btn.click_input()
                    time.sleep(2)
                    return True
                except:
                    pass
    print(f"  WARNING: Nav button for '{page_name}' not found, trying keyboard")
    return False

# Take screenshots for each page
pages = ['accounts', 'transactions', 'transfers', 'categories',
         'budgets', 'recurring', 'notifications', 'reports', 'settings']

for i, page in enumerate(pages, start=3):
    print(f"\n=== {i}. {page.capitalize()} ===")
    clicked = click_nav(page)
    if not clicked:
        print(f"  Skipping {page} - no nav button found")
        continue
    time.sleep(1)
    screenshot_window(main_hwnd, f"{page}.png")

# Cleanup
print("\n=== Done! ===")
time.sleep(1)

# List all screenshots
print("\nScreenshots taken:")
for f in sorted(os.listdir(SCREENSHOTS_DIR)):
    if f.endswith('.png'):
        size = os.path.getsize(os.path.join(SCREENSHOTS_DIR, f))
        print(f"  {f}: {size//1024} KB")

# Don't kill the app - let user see it
print(f"\nPinkCoin is still running (PID: {app.process})")
print("Run: taskkill /F /IM PinkCoin.exe to close it")
