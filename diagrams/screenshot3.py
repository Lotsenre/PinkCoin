"""Take missing screenshots: Transactions (Операции) and Recurring (Регулярные)"""
import time
import os
import ctypes
from pywinauto import Application
from PIL import ImageGrab

SCREENSHOTS_DIR = r"C:\Users\Ernesto\Desktop\Виктория\screenshots"
user32 = ctypes.windll.user32

class RECT(ctypes.Structure):
    _fields_ = [("left", ctypes.c_long), ("top", ctypes.c_long),
                ("right", ctypes.c_long), ("bottom", ctypes.c_long)]

def screenshot_window(hwnd, filename):
    user32.SetForegroundWindow(hwnd)
    time.sleep(0.5)
    rect = RECT()
    user32.GetWindowRect(hwnd, ctypes.byref(rect))
    img = ImageGrab.grab(bbox=(rect.left + 1, rect.top + 1, rect.right - 1, rect.bottom - 1))
    filepath = os.path.join(SCREENSHOTS_DIR, filename)
    img.save(filepath, "PNG")
    size = os.path.getsize(filepath)
    print(f"  Saved: {filename} ({img.width}x{img.height}, {size//1024} KB)")

# Connect to running PinkCoin
EXE_PATH = r"C:\Users\Ernesto\Desktop\Виктория\PinkCoin\bin\Release\net8.0-windows\PinkCoin.exe"
app = Application(backend='uia').connect(path=EXE_PATH)
main_win = app.window(title="PinkCoin")
main_win.set_focus()
time.sleep(0.5)

hwnd = main_win.handle

# Find all buttons and list them
all_buttons = main_win.descendants(control_type="Button")
for b in all_buttons:
    txt = b.window_text().strip()
    if txt:
        print(f"  Button: '{txt}'")

# Click "Операции" for transactions
print("\n=== Transactions (Операции) ===")
for b in all_buttons:
    txt = b.window_text().strip()
    if 'перации' in txt.lower() or 'операции' in txt.lower():
        print(f"  Clicking: '{txt}'")
        b.click_input()
        time.sleep(2)
        screenshot_window(hwnd, "transactions.png")
        break
else:
    print("  WARNING: Операции button not found!")

# Click "Регулярные" for recurring
print("\n=== Recurring (Регулярные) ===")
# Re-fetch buttons after navigation
all_buttons = main_win.descendants(control_type="Button")
for b in all_buttons:
    txt = b.window_text().strip()
    if 'егулярн' in txt.lower() or 'регулярные' in txt.lower():
        print(f"  Clicking: '{txt}'")
        b.click_input()
        time.sleep(2)
        screenshot_window(hwnd, "recurring.png")
        break
else:
    print("  WARNING: Регулярные button not found!")

print("\nDone!")

# List all screenshots
print("\nAll screenshots:")
for f in sorted(os.listdir(SCREENSHOTS_DIR)):
    if f.endswith('.png'):
        size = os.path.getsize(os.path.join(SCREENSHOTS_DIR, f))
        print(f"  {f}: {size//1024} KB")
