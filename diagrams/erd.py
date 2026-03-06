"""ER Diagram for PinkCoin database - all 8 tables with fields"""
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Rectangle
import matplotlib.patches as mpatches

fig, ax = plt.subplots(1, 1, figsize=(22, 18))
ax.set_xlim(0, 22)
ax.set_ylim(0, 18)
ax.set_aspect('equal')
ax.axis('off')

# Title
ax.text(11, 17.5, 'ER-диаграмма базы данных «PinkCoin»',
        ha='center', va='center', fontsize=16, fontweight='bold')

# Colors
HEADER_COLOR = '#E882B4'
BODY_COLOR = '#FFF0F5'
PK_COLOR = '#FFB3C6'
FK_COLOR = '#FFDCE8'
BORDER_COLOR = '#C06090'

def draw_table(ax, x, y, name, fields, width=4.0):
    """Draw a database table entity.
    fields: list of (name, type, constraint) where constraint is 'PK', 'FK', or ''
    """
    header_h = 0.5
    row_h = 0.32
    total_h = header_h + len(fields) * row_h + 0.1

    # Background
    bg = FancyBboxPatch((x, y - total_h), width, total_h,
                         boxstyle="round,pad=0.05", facecolor=BODY_COLOR,
                         edgecolor=BORDER_COLOR, linewidth=1.5)
    ax.add_patch(bg)

    # Header
    hdr = Rectangle((x + 0.05, y - header_h), width - 0.1, header_h,
                     facecolor=HEADER_COLOR, edgecolor='none')
    ax.add_patch(hdr)
    ax.text(x + width/2, y - header_h/2, name, ha='center', va='center',
            fontsize=10, fontweight='bold', color='white')

    # Fields
    for i, (fname, ftype, constraint) in enumerate(fields):
        fy = y - header_h - (i + 0.5) * row_h - 0.05
        # Highlight PK/FK
        if constraint == 'PK':
            row_bg = Rectangle((x + 0.05, fy - row_h/2 + 0.02), width - 0.1, row_h - 0.04,
                               facecolor=PK_COLOR, edgecolor='none', alpha=0.5)
            ax.add_patch(row_bg)
        elif constraint == 'FK':
            row_bg = Rectangle((x + 0.05, fy - row_h/2 + 0.02), width - 0.1, row_h - 0.04,
                               facecolor=FK_COLOR, edgecolor='none', alpha=0.5)
            ax.add_patch(row_bg)

        prefix = 'PK ' if constraint == 'PK' else ('FK ' if constraint == 'FK' else '    ')
        ax.text(x + 0.2, fy, f'{prefix}{fname}', ha='left', va='center', fontsize=7.5,
                fontweight='bold' if constraint == 'PK' else 'normal')
        ax.text(x + width - 0.2, fy, ftype, ha='right', va='center', fontsize=7,
                color='#888')

    return (x, y, x + width, y - total_h)

# Table positions and definitions
# users (center top)
users_fields = [
    ('id', 'SERIAL', 'PK'),
    ('username', 'VARCHAR(100)', ''),
    ('email', 'VARCHAR(255)', ''),
    ('password_hash', 'VARCHAR(255)', ''),
    ('preferred_currency', 'VARCHAR(10)', ''),
    ('created_at', 'TIMESTAMP', ''),
    ('updated_at', 'TIMESTAMP', ''),
]
users_box = draw_table(ax, 9, 16.8, 'users', users_fields, 4.0)

# accounts (left middle)
accounts_fields = [
    ('id', 'SERIAL', 'PK'),
    ('user_id', 'INTEGER', 'FK'),
    ('name', 'VARCHAR(100)', ''),
    ('balance', 'DECIMAL(15,2)', ''),
    ('currency', 'VARCHAR(10)', ''),
    ('type', 'VARCHAR(20)', ''),
    ('is_active', 'BOOLEAN', ''),
    ('created_at', 'TIMESTAMP', ''),
]
accounts_box = draw_table(ax, 0.5, 11.5, 'accounts', accounts_fields, 4.0)

# categories (right middle)
categories_fields = [
    ('id', 'SERIAL', 'PK'),
    ('user_id', 'INTEGER', 'FK'),
    ('name', 'VARCHAR(100)', ''),
    ('type', 'VARCHAR(10)', ''),
    ('color', 'VARCHAR(7)', ''),
    ('icon', 'VARCHAR(50)', ''),
    ('is_active', 'BOOLEAN', ''),
    ('created_at', 'TIMESTAMP', ''),
]
categories_box = draw_table(ax, 17.5, 11.5, 'categories', categories_fields, 4.0)

# transactions (center middle)
transactions_fields = [
    ('id', 'SERIAL', 'PK'),
    ('account_id', 'INTEGER', 'FK'),
    ('category_id', 'INTEGER', 'FK'),
    ('type', 'VARCHAR(10)', ''),
    ('amount', 'DECIMAL(15,2)', ''),
    ('description', 'TEXT', ''),
    ('transaction_date', 'DATE', ''),
    ('created_at', 'TIMESTAMP', ''),
    ('updated_at', 'TIMESTAMP', ''),
]
transactions_box = draw_table(ax, 9, 11.0, 'transactions', transactions_fields, 4.0)

# budgets (far right)
budgets_fields = [
    ('id', 'SERIAL', 'PK'),
    ('user_id', 'INTEGER', 'FK'),
    ('category_id', 'INTEGER', 'FK'),
    ('limit_amount', 'DECIMAL(15,2)', ''),
    ('month', 'SMALLINT', ''),
    ('year', 'SMALLINT', ''),
    ('created_at', 'TIMESTAMP', ''),
]
budgets_box = draw_table(ax, 17.5, 5.5, 'budgets', budgets_fields, 4.0)

# transfers (left bottom)
transfers_fields = [
    ('id', 'SERIAL', 'PK'),
    ('user_id', 'INTEGER', 'FK'),
    ('from_account_id', 'INTEGER', 'FK'),
    ('to_account_id', 'INTEGER', 'FK'),
    ('amount', 'DECIMAL(15,2)', ''),
    ('description', 'TEXT', ''),
    ('transfer_date', 'DATE', ''),
    ('created_at', 'TIMESTAMP', ''),
]
transfers_box = draw_table(ax, 0.5, 5.5, 'transfers', transfers_fields, 4.0)

# recurring_transactions (center bottom)
recurring_fields = [
    ('id', 'SERIAL', 'PK'),
    ('user_id', 'INTEGER', 'FK'),
    ('account_id', 'INTEGER', 'FK'),
    ('category_id', 'INTEGER', 'FK'),
    ('type', 'VARCHAR(10)', ''),
    ('amount', 'DECIMAL(15,2)', ''),
    ('description', 'TEXT', ''),
    ('frequency', 'VARCHAR(20)', ''),
    ('day_of_month', 'SMALLINT', ''),
    ('next_date', 'DATE', ''),
    ('is_active', 'BOOLEAN', ''),
    ('created_at', 'TIMESTAMP', ''),
]
recurring_box = draw_table(ax, 5.5, 5.5, 'recurring_transactions', recurring_fields, 5.0)

# notifications (far right bottom)
notifications_fields = [
    ('id', 'SERIAL', 'PK'),
    ('user_id', 'INTEGER', 'FK'),
    ('budget_id', 'INTEGER', 'FK'),
    ('type', 'VARCHAR(50)', ''),
    ('message', 'TEXT', ''),
    ('is_read', 'BOOLEAN', ''),
    ('created_at', 'TIMESTAMP', ''),
]
notifications_box = draw_table(ax, 12, 5.5, 'notifications', notifications_fields, 4.0)

# Relationship lines with cardinality
def rel_line(ax, x1, y1, x2, y2, card1='1', card2='*'):
    ax.plot([x1, x2], [y1, y2], color='#C06090', linewidth=1.5)
    # Cardinality labels
    dx = x2 - x1
    dy = y2 - y1
    d = (dx**2 + dy**2)**0.5
    if d > 0:
        # Near start
        ax.text(x1 + dx * 0.08 + 0.15, y1 + dy * 0.08 + 0.15, card1,
                fontsize=9, fontweight='bold', color='#C06090')
        # Near end
        ax.text(x2 - dx * 0.08 + 0.15, y2 - dy * 0.08 + 0.15, card2,
                fontsize=9, fontweight='bold', color='#C06090')

# users → accounts (1:N)
rel_line(ax, 9, 14.5, 4.5, 11.5, '1', '*')

# users → categories (1:N)
rel_line(ax, 13, 14.5, 17.5, 11.5, '1', '*')

# users → transactions (through accounts) - shown via accounts
# accounts → transactions (1:N)
rel_line(ax, 4.5, 9.5, 9, 9.5, '1', '*')

# categories → transactions (1:N)
rel_line(ax, 17.5, 9.5, 13, 9.5, '1', '*')

# users → budgets (1:N)
rel_line(ax, 13, 14.0, 19.5, 5.5, '1', '*')

# categories → budgets (1:N)
rel_line(ax, 19.5, 8.5, 19.5, 5.5, '1', '*')

# users → transfers (1:N)
rel_line(ax, 9, 14.5, 2.5, 5.5, '1', '*')

# accounts → transfers (from_account, to_account)
rel_line(ax, 2.5, 8.5, 2.5, 5.5, '1', '*')

# users → recurring (1:N)
rel_line(ax, 11, 14.0, 8, 5.5, '1', '*')

# accounts → recurring (1:N)
rel_line(ax, 2.5, 8.5, 6.5, 5.5, '1', '*')

# categories → recurring (1:N)
rel_line(ax, 19.5, 8.5, 9.5, 5.5, '1', '*')

# users → notifications (1:N)
rel_line(ax, 12, 14.0, 14, 5.5, '1', '*')

# budgets → notifications (1:N, nullable)
rel_line(ax, 17.5, 3.5, 16, 4.0, '0..1', '*')

# Legend
legend_y = 0.5
ax.text(1, legend_y + 0.4, 'Обозначения:', fontsize=9, fontweight='bold')
pk_patch = mpatches.Patch(facecolor=PK_COLOR, edgecolor=BORDER_COLOR, label='Первичный ключ (PK)')
fk_patch = mpatches.Patch(facecolor=FK_COLOR, edgecolor=BORDER_COLOR, label='Внешний ключ (FK)')
ax.legend(handles=[pk_patch, fk_patch], loc='lower left', fontsize=8,
          bbox_to_anchor=(0.05, 0.01))

plt.tight_layout()
plt.savefig('C:/Users/Ernesto/Desktop/Виктория/diagrams/erd.png', dpi=180,
            bbox_inches='tight', facecolor='white', edgecolor='none')
plt.close()
print("erd.png saved")
