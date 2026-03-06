"""Use Case Diagram for PinkCoin - Personal Budget Management System"""
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
import matplotlib.patches as mpatches
from matplotlib.patches import FancyBboxPatch, Ellipse
import numpy as np

fig, ax = plt.subplots(1, 1, figsize=(14, 16))
ax.set_xlim(0, 14)
ax.set_ylim(0, 16)
ax.set_aspect('equal')
ax.axis('off')

# Title
ax.text(7, 15.5, 'Диаграмма вариантов использования ИС «PinkCoin»',
        ha='center', va='center', fontsize=14, fontweight='bold')

# System boundary
system_rect = FancyBboxPatch((3, 0.5), 9.5, 14.2, boxstyle="round,pad=0.3",
                              facecolor='#FFF8FA', edgecolor='#C06090', linewidth=2)
ax.add_patch(system_rect)
ax.text(7.75, 14.3, '«system»\nPinkCoin', ha='center', va='center',
        fontsize=11, fontstyle='italic', color='#C06090')

# Actor - User (stick figure)
def draw_actor(ax, x, y, label):
    # Head
    head = plt.Circle((x, y + 0.4), 0.2, fill=False, edgecolor='#333', linewidth=1.5)
    ax.add_patch(head)
    # Body
    ax.plot([x, x], [y + 0.2, y - 0.2], color='#333', linewidth=1.5)
    # Arms
    ax.plot([x - 0.3, x + 0.3], [y + 0.05, y + 0.05], color='#333', linewidth=1.5)
    # Legs
    ax.plot([x, x - 0.25], [y - 0.2, y - 0.55], color='#333', linewidth=1.5)
    ax.plot([x, x + 0.25], [y - 0.2, y - 0.55], color='#333', linewidth=1.5)
    # Label
    ax.text(x, y - 0.8, label, ha='center', va='center', fontsize=11, fontweight='bold')

draw_actor(ax, 1.3, 8.5, 'Пользователь')

# Use cases
use_cases = [
    (7.5, 13.2, 'Регистрация'),
    (7.5, 12.0, 'Авторизация'),
    (7.5, 10.8, 'Управление счетами'),
    (7.5, 9.6, 'Управление категориями'),
    (7.5, 8.4, 'Управление транзакциями'),
    (7.5, 7.2, 'Переводы между счетами'),
    (7.5, 6.0, 'Настройка бюджетов'),
    (7.5, 4.8, 'Повторяющиеся платежи'),
    (7.5, 3.6, 'Просмотр уведомлений'),
    (7.5, 2.4, 'Формирование отчётов'),
    (7.5, 1.2, 'Настройки профиля'),
]

for (cx, cy, label) in use_cases:
    ellipse = Ellipse((cx, cy), 4.5, 0.85, facecolor='#FFDCE8', edgecolor='#E882B4', linewidth=1.5)
    ax.add_patch(ellipse)
    ax.text(cx, cy, label, ha='center', va='center', fontsize=10)

# Association lines from actor to use cases
actor_x = 1.8
for (cx, cy, _) in use_cases:
    ax.annotate('', xy=(cx - 2.25, cy), xytext=(actor_x, 8.5),
                arrowprops=dict(arrowstyle='-', color='#666', lw=0.8))

# <<include>> relationships
def draw_include(ax, from_xy, to_xy):
    ax.annotate('', xy=to_xy, xytext=from_xy,
                arrowprops=dict(arrowstyle='->', color='#999', lw=1.0, linestyle='dashed'))
    mx = (from_xy[0] + to_xy[0]) / 2
    my = (from_xy[1] + to_xy[1]) / 2
    ax.text(mx + 0.4, my, '«include»', ha='center', va='center',
            fontsize=7, fontstyle='italic', color='#888',
            bbox=dict(boxstyle='round,pad=0.15', facecolor='white', edgecolor='none'))

# "Формирование отчётов" includes "Экспорт CSV"
ellipse_csv = Ellipse((11.2, 1.6), 2.8, 0.7, facecolor='#FFE8F0', edgecolor='#E882B4', linewidth=1.0)
ax.add_patch(ellipse_csv)
ax.text(11.2, 1.6, 'Экспорт в CSV', ha='center', va='center', fontsize=9)
draw_include(ax, (9.7, 2.4), (10.0, 1.8))

# "Настройка бюджетов" includes "Проверка лимитов"
ellipse_check = Ellipse((11.2, 5.5), 2.8, 0.7, facecolor='#FFE8F0', edgecolor='#E882B4', linewidth=1.0)
ax.add_patch(ellipse_check)
ax.text(11.2, 5.5, 'Проверка лимитов', ha='center', va='center', fontsize=9)
draw_include(ax, (9.7, 6.0), (10.0, 5.7))

plt.tight_layout()
plt.savefig('C:/Users/Ernesto/Desktop/Виктория/diagrams/use_case.png', dpi=200, bbox_inches='tight',
            facecolor='white', edgecolor='none')
plt.close()
print("use_case.png saved")
