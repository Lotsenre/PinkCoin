"""Sequence Diagram - Transaction Creation in PinkCoin"""
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Rectangle
import matplotlib.patches as mpatches

fig, ax = plt.subplots(1, 1, figsize=(16, 14))
ax.set_xlim(0, 16)
ax.set_ylim(0, 14)
ax.set_aspect('equal')
ax.axis('off')

# Title
ax.text(8, 13.5, 'Диаграмма последовательности: создание транзакции',
        ha='center', va='center', fontsize=14, fontweight='bold')

# Lifelines positions
lifelines = [
    (2, 'Пользователь'),
    (5.5, 'TransactionsPage'),
    (9, 'TransactionService'),
    (12.5, 'AppDbContext /\nPostgreSQL'),
]

# Draw lifeline boxes and dashed lines
for (x, label) in lifelines:
    box = FancyBboxPatch((x - 1.1, 12.5), 2.2, 0.8, boxstyle="round,pad=0.1",
                          facecolor='#FFDCE8', edgecolor='#C06090', linewidth=1.5)
    ax.add_patch(box)
    ax.text(x, 12.9, label, ha='center', va='center', fontsize=9, fontweight='bold')
    # Dashed lifeline
    ax.plot([x, x], [12.5, 1.0], color='#999', linewidth=0.8, linestyle='--')

# Activation bars
def activation(ax, x, y_top, y_bottom, color='#FFE8F0'):
    rect = Rectangle((x - 0.15, y_bottom), 0.3, y_top - y_bottom,
                      facecolor=color, edgecolor='#C06090', linewidth=1)
    ax.add_patch(rect)

# Messages
def message(ax, x1, x2, y, text, dashed=False, response=False):
    style = '->' if not response else '->'
    ls = '--' if dashed or response else '-'
    color = '#666' if response else '#333'
    ax.annotate('', xy=(x2, y), xytext=(x1, y),
                arrowprops=dict(arrowstyle='->', color=color, lw=1.3,
                              linestyle=ls))
    mx = (x1 + x2) / 2
    ax.text(mx, y + 0.2, text, ha='center', va='bottom', fontsize=8.5,
            color=color, fontstyle='italic' if response else 'normal',
            bbox=dict(boxstyle='round,pad=0.1', facecolor='white', edgecolor='none', alpha=0.9))

# Step numbers
steps_y = 12.0

# Activations
activation(ax, 2, 12.0, 1.5)
activation(ax, 5.5, 11.5, 2.0)
activation(ax, 9, 10.5, 3.0)
activation(ax, 12.5, 9.5, 4.0)

y = 11.8
message(ax, 2, 5.5, y, '1: Нажимает «Добавить транзакцию»')
y -= 0.9
message(ax, 5.5, 5.5 + 0.5, y, '1.1: Открывает AddTransactionDialog')
ax.annotate('', xy=(5.5, y - 0.05), xytext=(5.5 + 0.5, y - 0.05),
            arrowprops=dict(arrowstyle='->', color='#333', lw=1))

y -= 0.9
message(ax, 2, 5.5, y, '2: Заполняет форму, нажимает «Сохранить»')

y -= 0.9
message(ax, 5.5, 9, y, '3: CreateTransactionAsync(transaction)')

y -= 0.9
message(ax, 9, 12.5, y, '3.1: Transactions.AddAsync(entity)')

y -= 0.9
message(ax, 9, 12.5, y, '3.2: Находит Account по AccountId')

y -= 0.9
message(ax, 9, 12.5, y, '3.3: Обновляет Account.Balance (+/-)')

y -= 0.9
message(ax, 9, 12.5, y, '3.4: SaveChangesAsync()')

y -= 0.9
message(ax, 12.5, 9, y, '3.5: Подтверждение сохранения', response=True)

y -= 0.9
message(ax, 9, 5.5, y, '4: Возвращает Transaction', response=True)

y -= 0.9
message(ax, 5.5, 5.5 + 0.5, y, '4.1: LoadDataAsync() — обновление списка')
ax.annotate('', xy=(5.5, y - 0.05), xytext=(5.5 + 0.5, y - 0.05),
            arrowprops=dict(arrowstyle='->', color='#333', lw=1))

y -= 0.9
message(ax, 5.5, 2, y, '5: Отображает обновлённый список', response=True)

# Alt fragment (type check)
alt_y_top = 7.2
alt_y_bot = 5.8
alt_rect = FancyBboxPatch((8, alt_y_bot), 5.5, alt_y_top - alt_y_bot,
                            boxstyle="round,pad=0.1", facecolor='#FFF8FA',
                            edgecolor='#E882B4', linewidth=1.0, linestyle='--')
ax.add_patch(alt_rect)
ax.text(8.3, alt_y_top - 0.15, 'alt', fontsize=8, fontweight='bold', color='#C06090',
        bbox=dict(boxstyle='round,pad=0.1', facecolor='#FFB3C6', edgecolor='#C06090'))
ax.text(8.5, 6.8, '[type = income] → Balance += Amount', fontsize=7.5, color='#4CAF50')
ax.plot([8, 13.5], [6.5, 6.5], color='#E882B4', linewidth=0.8, linestyle='--')
ax.text(8.5, 6.2, '[type = expense] → Balance -= Amount', fontsize=7.5, color='#E53935')

plt.tight_layout()
plt.savefig('C:/Users/Ernesto/Desktop/Виктория/diagrams/sequence_auth.png', dpi=200,
            bbox_inches='tight', facecolor='white', edgecolor='none')
plt.close()
print("sequence_auth.png saved")
