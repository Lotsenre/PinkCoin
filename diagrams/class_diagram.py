"""Class Diagram for PinkCoin - Models, Services, Data layers"""
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Rectangle
import matplotlib.patches as mpatches

fig, ax = plt.subplots(1, 1, figsize=(24, 20))
ax.set_xlim(0, 24)
ax.set_ylim(0, 20)
ax.set_aspect('equal')
ax.axis('off')

# Title
ax.text(12, 19.5, 'Диаграмма классов ИС «PinkCoin»',
        ha='center', va='center', fontsize=16, fontweight='bold')

# Colors
MODEL_HEADER = '#E882B4'
SERVICE_HEADER = '#9C7BB5'
INTERFACE_HEADER = '#7BB5A3'
DATA_HEADER = '#B5A37B'
BODY_COLOR = '#FFF8FA'
BORDER = '#666'

def draw_class(ax, x, y, name, stereotype, attributes, methods, width=4.5, header_color=MODEL_HEADER):
    attr_h = len(attributes) * 0.25 if attributes else 0.25
    meth_h = len(methods) * 0.25 if methods else 0.25
    header_h = 0.65 if stereotype else 0.45
    total_h = header_h + attr_h + meth_h + 0.3

    # Background
    bg = FancyBboxPatch((x, y - total_h), width, total_h,
                         boxstyle="round,pad=0.03", facecolor=BODY_COLOR,
                         edgecolor=BORDER, linewidth=1.2)
    ax.add_patch(bg)

    # Header
    hdr = Rectangle((x + 0.02, y - header_h), width - 0.04, header_h,
                     facecolor=header_color, edgecolor='none')
    ax.add_patch(hdr)

    ty = y - 0.15
    if stereotype:
        ax.text(x + width/2, ty, f'«{stereotype}»', ha='center', va='center',
                fontsize=7, fontstyle='italic', color='white')
        ty -= 0.25
    ax.text(x + width/2, ty, name, ha='center', va='center',
            fontsize=8.5, fontweight='bold', color='white')

    # Divider line after header
    div_y = y - header_h
    ax.plot([x + 0.05, x + width - 0.05], [div_y, div_y], color='#ccc', linewidth=0.5)

    # Attributes
    for i, attr in enumerate(attributes):
        ay = div_y - (i + 0.5) * 0.25 - 0.05
        ax.text(x + 0.15, ay, attr, ha='left', va='center', fontsize=6.5, family='monospace')

    # Divider before methods
    div2_y = div_y - attr_h - 0.05
    ax.plot([x + 0.05, x + width - 0.05], [div2_y, div2_y], color='#ccc', linewidth=0.5)

    # Methods
    for i, meth in enumerate(methods):
        my = div2_y - (i + 0.5) * 0.25 - 0.05
        ax.text(x + 0.15, my, meth, ha='left', va='center', fontsize=6.5, family='monospace')

    return (x, y, x + width, y - total_h)

# Package labels
def package_label(ax, x, y, w, h, name):
    rect = FancyBboxPatch((x, y - h), w, h, boxstyle="round,pad=0.1",
                           facecolor='none', edgecolor='#aaa', linewidth=1, linestyle='--')
    ax.add_patch(rect)
    ax.text(x + 0.2, y - 0.15, name, fontsize=9, fontweight='bold', color='#888',
            bbox=dict(boxstyle='round,pad=0.1', facecolor='white', edgecolor='#aaa'))

# ===== MODELS PACKAGE =====
package_label(ax, 0.2, 19.0, 23.5, 7.5, 'Models')

draw_class(ax, 0.5, 18.5, 'User', 'entity',
    ['+ Id: int', '+ Username: string', '+ Email: string',
     '+ PasswordHash: string', '+ PreferredCurrency: string',
     '+ CreatedAt: DateTime'],
    ['+ Accounts: ICollection<Account>',
     '+ Categories: ICollection<Category>',
     '+ Budgets: ICollection<Budget>'],
    width=4.5, header_color=MODEL_HEADER)

draw_class(ax, 5.5, 18.5, 'Account', 'entity',
    ['+ Id: int', '+ UserId: int', '+ Name: string',
     '+ Balance: decimal', '+ Currency: string',
     '+ Type: string', '+ IsActive: bool'],
    ['+ User: User',
     '+ Transactions: ICollection'],
    width=4.0, header_color=MODEL_HEADER)

draw_class(ax, 10, 18.5, 'Transaction', 'entity',
    ['+ Id: int', '+ AccountId: int', '+ CategoryId: int',
     '+ Type: string', '+ Amount: decimal',
     '+ Description: string?', '+ TransactionDate: DateOnly'],
    ['+ Account: Account',
     '+ Category: Category'],
    width=4.2, header_color=MODEL_HEADER)

draw_class(ax, 14.8, 18.5, 'Category', 'entity',
    ['+ Id: int', '+ UserId: int', '+ Name: string',
     '+ Type: string', '+ Color: string',
     '+ Icon: string?', '+ IsActive: bool'],
    ['+ User: User',
     '+ Transactions: ICollection',
     '+ Budgets: ICollection'],
    width=4.2, header_color=MODEL_HEADER)

draw_class(ax, 19.5, 18.5, 'Budget', 'entity',
    ['+ Id: int', '+ UserId: int', '+ CategoryId: int',
     '+ LimitAmount: decimal', '+ Month: short',
     '+ Year: short'],
    ['+ User: User', '+ Category: Category'],
    width=4.0, header_color=MODEL_HEADER)

draw_class(ax, 0.5, 14.0, 'Transfer', 'entity',
    ['+ Id: int', '+ UserId: int',
     '+ FromAccountId: int', '+ ToAccountId: int',
     '+ Amount: decimal', '+ TransferDate: DateOnly'],
    ['+ User: User', '+ FromAccount: Account',
     '+ ToAccount: Account'],
    width=4.5, header_color=MODEL_HEADER)

draw_class(ax, 5.5, 14.0, 'RecurringTransaction', 'entity',
    ['+ Id: int', '+ UserId: int',
     '+ AccountId: int', '+ CategoryId: int',
     '+ Amount: decimal', '+ Frequency: string',
     '+ NextDate: DateOnly', '+ IsActive: bool'],
    ['+ User: User', '+ Account: Account',
     '+ Category: Category'],
    width=4.5, header_color=MODEL_HEADER)

draw_class(ax, 10.5, 14.0, 'Notification', 'entity',
    ['+ Id: int', '+ UserId: int',
     '+ BudgetId: int?', '+ Type: string',
     '+ Message: string', '+ IsRead: bool'],
    ['+ User: User', '+ Budget: Budget?'],
    width=4.0, header_color=MODEL_HEADER)

# ===== SERVICES PACKAGE =====
package_label(ax, 0.2, 11.0, 23.5, 5.5, 'Services')

# Interfaces
draw_class(ax, 0.5, 10.5, 'IAuthService', 'interface', [],
    ['+ LoginAsync(email, password)',
     '+ RegisterAsync(username, email, pwd)',
     '+ ChangePasswordAsync(userId, old, new)'],
    width=4.5, header_color=INTERFACE_HEADER)

draw_class(ax, 5.5, 10.5, 'ITransactionService', 'interface', [],
    ['+ GetTransactionsAsync(userId, ...)',
     '+ CreateTransactionAsync(tx)',
     '+ UpdateTransactionAsync(tx)',
     '+ DeleteTransactionAsync(txId)',
     '+ GetTotalIncomeAsync(userId, m, y)'],
    width=4.8, header_color=INTERFACE_HEADER)

draw_class(ax, 11, 10.5, 'IBudgetService', 'interface', [],
    ['+ GetBudgetsAsync(userId, m, y)',
     '+ SetBudgetAsync(budget)',
     '+ CopyBudgetsFromPrevMonth(...)',
     '+ CheckBudgetWarningsAsync(...)'],
    width=4.5, header_color=INTERFACE_HEADER)

draw_class(ax, 16, 10.5, 'IReportService', 'interface', [],
    ['+ GetMonthlyReportAsync(userId, y)',
     '+ GetCategoryBreakdownAsync(...)',
     '+ ExportToCsvAsync(userId, from, to)'],
    width=4.8, header_color=INTERFACE_HEADER)

# Implementations
draw_class(ax, 0.5, 7.5, 'AuthService', '', [],
    ['+ LoginAsync()', '+ RegisterAsync()',
     '+ ChangePasswordAsync()'],
    width=4.5, header_color=SERVICE_HEADER)

draw_class(ax, 5.5, 7.5, 'TransactionService', '', [],
    ['+ CreateTransactionAsync()',
     '+ UpdateTransactionAsync()',
     '+ GetTransactionsAsync()'],
    width=4.8, header_color=SERVICE_HEADER)

draw_class(ax, 11, 7.5, 'BudgetService', '', [],
    ['+ SetBudgetAsync()',
     '+ CheckBudgetWarningsAsync()',
     '+ CopyBudgetsFromPrevMonth()'],
    width=4.5, header_color=SERVICE_HEADER)

draw_class(ax, 16, 7.5, 'ReportService', '', [],
    ['+ GetMonthlyReportAsync()',
     '+ GetCategoryBreakdownAsync()',
     '+ ExportToCsvAsync()'],
    width=4.8, header_color=SERVICE_HEADER)

# ===== DATA PACKAGE =====
package_label(ax, 0.2, 5.0, 11, 2.5, 'Data')

draw_class(ax, 0.5, 4.5, 'AppDbContext', 'DbContext',
    ['+ Users: DbSet<User>',
     '+ Accounts: DbSet<Account>',
     '+ Transactions: DbSet<Transaction>',
     '+ Categories: DbSet<Category>',
     '+ Budgets: DbSet<Budget>',
     '+ Transfers: DbSet<Transfer>',
     '+ RecurringTransactions: DbSet',
     '+ Notifications: DbSet'],
    ['# OnModelCreating(builder)'],
    width=5.5, header_color=DATA_HEADER)

draw_class(ax, 7, 4.5, 'LocalizationManager', 'static',
    ['- _currentLang: string',
     '+ CurrencySymbol: string'],
    ['+ SetLanguage(lang: string)',
     '+ Get(key: string): string',
     '+ FormatAmount(amount): string'],
    width=4.0, header_color=DATA_HEADER)

# ===== RELATIONSHIP ARROWS =====
# Implementation arrows (dashed + hollow triangle): Service → Interface
def impl_arrow(ax, x1, y1, x2, y2):
    ax.annotate('', xy=(x2, y2), xytext=(x1, y1),
                arrowprops=dict(arrowstyle='-|>', color='#888', lw=1.0,
                              linestyle='--', mutation_scale=12))

impl_arrow(ax, 2.75, 7.5, 2.75, 8.5)
impl_arrow(ax, 7.9, 7.5, 7.9, 8.3)
impl_arrow(ax, 13.25, 7.5, 13.25, 8.5)
impl_arrow(ax, 18.4, 7.5, 18.4, 8.7)

# Dependency arrows: Services → AppDbContext
def dep_arrow(ax, x1, y1, x2, y2):
    ax.annotate('', xy=(x2, y2), xytext=(x1, y1),
                arrowprops=dict(arrowstyle='->', color='#aaa', lw=0.8,
                              linestyle='--'))

dep_arrow(ax, 2.75, 6.3, 3.2, 4.5)
dep_arrow(ax, 7.9, 6.3, 4.5, 4.5)
dep_arrow(ax, 13.25, 6.0, 5.5, 4.5)
dep_arrow(ax, 18.4, 6.0, 6.0, 4.0)

# Legend
legend_items = [
    mpatches.Patch(facecolor=MODEL_HEADER, label='Models (Entity)'),
    mpatches.Patch(facecolor=INTERFACE_HEADER, label='Interfaces'),
    mpatches.Patch(facecolor=SERVICE_HEADER, label='Services'),
    mpatches.Patch(facecolor=DATA_HEADER, label='Data Layer'),
]
ax.legend(handles=legend_items, loc='lower right', fontsize=9,
          bbox_to_anchor=(0.98, 0.02))

plt.tight_layout()
plt.savefig('C:/Users/Ernesto/Desktop/Виктория/diagrams/class_diagram.png', dpi=170,
            bbox_inches='tight', facecolor='white', edgecolor='none')
plt.close()
print("class_diagram.png saved")
