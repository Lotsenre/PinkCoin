"""Activity Diagram - Budget Checking Process in PinkCoin (clean arrows version)"""
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Circle, Polygon
import numpy as np

fig, ax = plt.subplots(1, 1, figsize=(14, 22))
ax.set_xlim(0, 14)
ax.set_ylim(0, 22)
ax.set_aspect('equal')
ax.axis('off')

# Title
ax.text(7, 21.5, 'Диаграмма деятельности: проверка бюджета',
        ha='center', va='center', fontsize=14, fontweight='bold')

# Colors
NODE_COLOR = '#FFDCE8'
EDGE_COLOR = '#C06090'
DECISION_COLOR = '#FFB3C6'
ARROW_COLOR = '#555'

# ============================================================
# Helpers
# ============================================================

def activity_node(ax, cx, cy, text, w=5.0, h=0.7):
    box = FancyBboxPatch((cx - w/2, cy - h/2), w, h, boxstyle="round,pad=0.15",
                          facecolor=NODE_COLOR, edgecolor=EDGE_COLOR, linewidth=1.5)
    ax.add_patch(box)
    ax.text(cx, cy, text, ha='center', va='center', fontsize=10)

def decision_node(ax, cx, cy, text, size=0.55):
    diamond = Polygon(
        [(cx, cy + size), (cx + size * 1.4, cy), (cx, cy - size), (cx - size * 1.4, cy)],
        facecolor=DECISION_COLOR, edgecolor=EDGE_COLOR, linewidth=1.5)
    ax.add_patch(diamond)
    ax.text(cx, cy, text, ha='center', va='center', fontsize=9, fontweight='bold')

def arrow_v(ax, x, y1, y2):
    """Vertical arrow from (x,y1) down to (x,y2)."""
    ax.annotate('', xy=(x, y2), xytext=(x, y1),
                arrowprops=dict(arrowstyle='->', color=ARROW_COLOR, lw=1.3))

def arrow_h(ax, x1, x2, y):
    """Horizontal arrow from (x1,y) to (x2,y)."""
    ax.annotate('', xy=(x2, y), xytext=(x1, y),
                arrowprops=dict(arrowstyle='->', color=ARROW_COLOR, lw=1.3))

def line_v(ax, x, y1, y2):
    """Vertical line (no arrowhead)."""
    ax.plot([x, x], [y1, y2], color=ARROW_COLOR, lw=1.3)

def line_h(ax, x1, x2, y):
    """Horizontal line (no arrowhead)."""
    ax.plot([x1, x2], [y, y], color=ARROW_COLOR, lw=1.3)

def label(ax, x, y, text, ha='center'):
    ax.text(x, y, text, ha=ha, va='center', fontsize=8.5,
            fontstyle='italic', color='#777',
            bbox=dict(boxstyle='round,pad=0.1', facecolor='white', edgecolor='none', alpha=0.9))

# ============================================================
# Layout — all on center column (cx=5.5), branches go right (cx=10.5)
# ============================================================

CX = 5.5        # Main column
RX = 10.5       # Right branch column
MERGE_X = 12.5  # Vertical merge rail (far right)

# --- Start ---
start = Circle((CX, 21.0), 0.2, facecolor='#333', edgecolor='#333')
ax.add_patch(start)

# --- 1. Пользователь создаёт транзакцию ---
y1 = 20.2
arrow_v(ax, CX, 20.8, y1 + 0.35)
activity_node(ax, CX, y1, 'Пользователь создаёт транзакцию')

# --- 2. Система сохраняет ---
y2 = 19.0
arrow_v(ax, CX, y1 - 0.35, y2 + 0.35)
activity_node(ax, CX, y2, 'Система сохраняет транзакцию в БД')

# --- 3. Обновляет баланс ---
y3 = 17.8
arrow_v(ax, CX, y2 - 0.35, y3 + 0.35)
activity_node(ax, CX, y3, 'Обновляет баланс счёта')

# --- Decision 1: Есть бюджет? ---
yd1 = 16.5
arrow_v(ax, CX, y3 - 0.35, yd1 + 0.55)
decision_node(ax, CX, yd1, 'Есть\nбюджет?')

# --- [Нет] → right → Завершение ---
yr_end = 16.5
arrow_h(ax, CX + 0.77, RX - 1.5, yr_end)
label(ax, (CX + 0.77 + RX - 1.5) / 2, yr_end + 0.25, '[Нет]')
activity_node(ax, RX, yr_end, 'Завершение\n(без проверки)', w=3.0, h=0.8)
# End node
end_r = Circle((RX, yr_end - 0.7), 0.18, facecolor='#333', edgecolor='#333')
ax.add_patch(end_r)
end_r_outer = Circle((RX, yr_end - 0.7), 0.26, fill=False, edgecolor='#333', linewidth=1.5)
ax.add_patch(end_r_outer)
arrow_v(ax, RX, yr_end - 0.4, yr_end - 0.44)

# --- [Да] → down ---
y4 = 15.1
arrow_v(ax, CX, yd1 - 0.55, y4 + 0.35)
label(ax, CX - 1.0, (yd1 - 0.55 + y4 + 0.35) / 2, '[Да]')
activity_node(ax, CX, y4, 'Подсчитывает расходы по категории за месяц')

# --- 5. Вычисляет процент ---
y5 = 13.8
arrow_v(ax, CX, y4 - 0.35, y5 + 0.35)
activity_node(ax, CX, y5, 'Вычисляет процент использования бюджета')

# --- Decision 2: >= 100%? ---
yd2 = 12.5
arrow_v(ax, CX, y5 - 0.35, yd2 + 0.55)
decision_node(ax, CX, yd2, '>= 100%?')

# --- [Да] → right → Exceeded ---
ye = 12.5
arrow_h(ax, CX + 0.77, RX - 1.5, ye)
label(ax, (CX + 0.77 + RX - 1.5) / 2, ye + 0.25, '[Да]')
activity_node(ax, RX, ye, 'Уведомление:\n\"Бюджет превышен!\"', w=3.5, h=0.8)

# From exceeded → down to merge rail → down
line_h(ax, RX + 1.75, MERGE_X, ye)       # right to rail
line_v(ax, MERGE_X, ye, 7.2)             # rail down (will collect all branches)

# --- [Нет] → down ---
yd3_y = 11.0
arrow_v(ax, CX, yd2 - 0.55, yd3_y + 0.55)
label(ax, CX - 1.0, (yd2 - 0.55 + yd3_y + 0.55) / 2, '[Нет]')

# --- Decision 3: >= 80%? ---
decision_node(ax, CX, yd3_y, '>= 80%?')

# --- [Да] → right → Warning ---
yw = 11.0
arrow_h(ax, CX + 0.77, RX - 1.5, yw)
label(ax, (CX + 0.77 + RX - 1.5) / 2, yw + 0.25, '[Да]')
activity_node(ax, RX, yw, 'Уведомление:\n\"Приближение к лимиту\"', w=3.5, h=0.8)

# From warning → right to merge rail
line_h(ax, RX + 1.75, MERGE_X, yw)       # right to rail (rail already drawn above)

# --- [Нет] → down → Бюджет в норме ---
y6 = 9.5
arrow_v(ax, CX, yd3_y - 0.55, y6 + 0.35)
label(ax, CX - 1.0, (yd3_y - 0.55 + y6 + 0.35) / 2, '[Нет]')
activity_node(ax, CX, y6, 'Бюджет в норме (прогресс-бар зелёный)')

# --- From "в норме" → down to merge ---
y_merge = 7.8
line_v(ax, CX, y6 - 0.35, y_merge)

# --- Merge rail comes in from right ---
# Rail goes from MERGE_X down to y_merge, then left to CX
line_v(ax, MERGE_X, 7.2, y_merge)        # rail down to merge level
line_h(ax, CX, MERGE_X, y_merge)         # horizontal merge line

# --- Merge diamond (horizontal bar) ---
# Small filled diamond as merge symbol
merge_diamond = Polygon(
    [(CX, y_merge + 0.15), (CX + 0.2, y_merge), (CX, y_merge - 0.15), (CX - 0.2, y_merge)],
    facecolor='#333', edgecolor='#333')
ax.add_patch(merge_diamond)

# --- Final activity ---
y7 = 6.8
arrow_v(ax, CX, y_merge - 0.15, y7 + 0.35)
activity_node(ax, CX, y7, 'Обновляет индикаторы на Dashboard')

# --- End ---
arrow_v(ax, CX, y7 - 0.35, 6.05)
end_main = Circle((CX, 5.8), 0.2, facecolor='#333', edgecolor='#333')
ax.add_patch(end_main)
end_main_outer = Circle((CX, 5.8), 0.28, fill=False, edgecolor='#333', linewidth=1.5)
ax.add_patch(end_main_outer)

plt.tight_layout()
plt.savefig('C:/Users/Ernesto/Desktop/Виктория/diagrams/activity_membership.png', dpi=200,
            bbox_inches='tight', facecolor='white', edgecolor='none')
plt.close()
print("activity_membership.png saved")
