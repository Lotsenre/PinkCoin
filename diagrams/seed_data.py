"""Seed test data for PinkCoin screenshots using psycopg2"""
import psycopg2
from datetime import date, timedelta, datetime
import random

conn = psycopg2.connect(host="localhost", port=5432, dbname="budget_db", user="postgres", password="root")
conn.autocommit = True
cur = conn.cursor()

USER_ID = 3

# Check user exists
cur.execute("SELECT id, username FROM users WHERE id=%s", (USER_ID,))
row = cur.fetchone()
if not row:
    print("User 3 not found!")
    exit(1)
print(f"User: {row}")

# Check if data already exists
cur.execute("SELECT count(*) FROM accounts WHERE user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Accounts already exist ({cnt}), skipping seed")
else:
    # Accounts
    accounts_data = [
        ('Основная карта', 45230.50, 'RUB', 'card'),
        ('Наличные', 5600.00, 'RUB', 'cash'),
        ('Сберегательный', 120000.00, 'RUB', 'savings'),
    ]
    for name, balance, currency, typ in accounts_data:
        cur.execute("""INSERT INTO accounts (user_id, name, balance, currency, type, is_active, created_at)
                       VALUES (%s, %s, %s, %s, %s, true, NOW())""",
                    (USER_ID, name, balance, currency, typ))
    print("Accounts created")

# Get account IDs
cur.execute("SELECT id, name FROM accounts WHERE user_id=%s ORDER BY id", (USER_ID,))
accounts = cur.fetchall()
print(f"Accounts: {accounts}")
main_acc_id = accounts[0][0]
cash_acc_id = accounts[1][0] if len(accounts) > 1 else main_acc_id

# Categories
cur.execute("SELECT count(*) FROM categories WHERE user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Categories already exist ({cnt}), skipping")
else:
    cats = [
        ('Зарплата', 'income', '#4CAF50', 'Wallet'),
        ('Фриланс', 'income', '#66BB6A', 'Laptop'),
        ('Продукты', 'expense', '#FF8FAB', 'ShoppingCart'),
        ('Транспорт', 'expense', '#FFB3C6', 'Car'),
        ('Развлечения', 'expense', '#E882B4', 'Movie'),
        ('Коммунальные', 'expense', '#C06090', 'Home'),
        ('Одежда', 'expense', '#FF6B8A', 'Hanger'),
        ('Здоровье', 'expense', '#F48FB1', 'Heart'),
    ]
    for name, typ, color, icon in cats:
        cur.execute("""INSERT INTO categories (user_id, name, type, color, icon, is_active, created_at)
                       VALUES (%s, %s, %s, %s, %s, true, NOW())""",
                    (USER_ID, name, typ, color, icon))
    print("Categories created")

# Get category IDs
cur.execute("SELECT id, name, type FROM categories WHERE user_id=%s ORDER BY id", (USER_ID,))
categories = cur.fetchall()
print(f"Categories: {categories}")

income_cats = [c for c in categories if c[2] == 'income']
expense_cats = [c for c in categories if c[2] == 'expense']

# Transactions - last 2 months of data
cur.execute("SELECT count(*) FROM transactions t JOIN accounts a ON t.account_id=a.id WHERE a.user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Transactions already exist ({cnt}), skipping")
else:
    today = date.today()
    transactions = []

    # Income transactions
    for month_offset in range(2):
        m = today.month - month_offset
        y = today.year
        if m <= 0:
            m += 12
            y -= 1

        # Salary
        if income_cats:
            transactions.append((main_acc_id, income_cats[0][0], 'income', 85000.00,
                                'Зарплата за месяц', date(y, m, 10)))
        # Freelance
        if len(income_cats) > 1:
            transactions.append((main_acc_id, income_cats[1][0], 'income', 25000.00,
                                'Проект на фрилансе', date(y, m, 15)))

    # Expense transactions
    expense_items = [
        ('Продукты на неделю', 3500, 0),
        ('Такси на работу', 850, 1),
        ('Кино с друзьями', 1200, 2),
        ('Квартплата', 8500, 3),
        ('Новая куртка', 4500, 4),
        ('Аптека', 1800, 5),
        ('Продукты выходные', 2800, 0),
        ('Метро проездной', 2500, 1),
        ('Ресторан', 3200, 2),
        ('Интернет', 900, 3),
        ('Продукты буднидел', 4200, 0),
        ('Бензин', 3800, 1),
    ]

    for month_offset in range(2):
        m = today.month - month_offset
        y = today.year
        if m <= 0:
            m += 12
            y -= 1

        for i, (desc, amount, cat_idx) in enumerate(expense_items):
            if cat_idx < len(expense_cats):
                day = min(5 + i * 2, 28)
                acc = main_acc_id if i % 3 != 0 else cash_acc_id
                transactions.append((acc, expense_cats[cat_idx][0], 'expense', float(amount),
                                    desc, date(y, m, day)))

    for acc_id, cat_id, typ, amount, desc, tx_date in transactions:
        cur.execute("""INSERT INTO transactions (account_id, category_id, type, amount, description, transaction_date, created_at, updated_at)
                       VALUES (%s, %s, %s, %s, %s, %s, NOW(), NOW())""",
                    (acc_id, cat_id, typ, amount, desc, tx_date))
    print(f"Transactions created: {len(transactions)}")

# Budgets for current month
cur.execute("SELECT count(*) FROM budgets WHERE user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Budgets already exist ({cnt}), skipping")
else:
    budget_limits = [
        (expense_cats[0][0], 15000),  # Продукты
        (expense_cats[1][0], 5000),   # Транспорт
        (expense_cats[2][0], 5000),   # Развлечения
        (expense_cats[3][0], 10000),  # Коммунальные
        (expense_cats[4][0], 8000),   # Одежда
    ]
    for cat_id, limit_amt in budget_limits:
        cur.execute("""INSERT INTO budgets (user_id, category_id, limit_amount, month, year, created_at)
                       VALUES (%s, %s, %s, %s, %s, NOW())""",
                    (USER_ID, cat_id, limit_amt, today.month, today.year))
    print(f"Budgets created: {len(budget_limits)}")

# Transfers
cur.execute("SELECT count(*) FROM transfers WHERE user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Transfers already exist ({cnt}), skipping")
else:
    if len(accounts) >= 2:
        cur.execute("""INSERT INTO transfers (user_id, from_account_id, to_account_id, amount, description, transfer_date, created_at)
                       VALUES (%s, %s, %s, 10000, 'На сбережения', %s, NOW())""",
                    (USER_ID, main_acc_id, accounts[2][0] if len(accounts) > 2 else accounts[1][0], today - timedelta(days=5)))
        cur.execute("""INSERT INTO transfers (user_id, from_account_id, to_account_id, amount, description, transfer_date, created_at)
                       VALUES (%s, %s, %s, 3000, 'Снятие наличных', %s, NOW())""",
                    (USER_ID, main_acc_id, cash_acc_id, today - timedelta(days=2)))
        print("Transfers created: 2")

# Recurring transactions
cur.execute("SELECT count(*) FROM recurring_transactions WHERE user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Recurring already exist ({cnt}), skipping")
else:
    next_month = today.replace(day=1) + timedelta(days=32)
    next_month = next_month.replace(day=1)

    recs = [
        (main_acc_id, expense_cats[3][0], 'expense', 8500, 'Квартплата', 'monthly', 5),
        (main_acc_id, expense_cats[1][0], 'expense', 2500, 'Метро проездной', 'monthly', 1),
        (main_acc_id, income_cats[0][0], 'income', 85000, 'Зарплата', 'monthly', 10),
    ]
    for acc_id, cat_id, typ, amount, desc, freq, day in recs:
        cur.execute("""INSERT INTO recurring_transactions (user_id, account_id, category_id, type, amount, description, frequency, day_of_month, next_date, is_active, created_at)
                       VALUES (%s, %s, %s, %s, %s, %s, %s, %s, %s, true, NOW())""",
                    (USER_ID, acc_id, cat_id, typ, amount, desc, freq, day, next_month.replace(day=day)))
    print(f"Recurring created: {len(recs)}")

# Notifications
cur.execute("SELECT count(*) FROM notifications WHERE user_id=%s", (USER_ID,))
cnt = cur.fetchone()[0]
if cnt > 0:
    print(f"Notifications already exist ({cnt}), skipping")
else:
    notifs = [
        ('budget_warning', 'Бюджет на продукты использован на 85%. Осталось 2250 ₽'),
        ('budget_exceeded', 'Бюджет на развлечения превышен! Потрачено 5400 ₽ из 5000 ₽'),
        ('recurring_due', 'Автоплатёж «Квартплата» будет выполнен через 3 дня'),
        ('budget_warning', 'Бюджет на транспорт использован на 92%. Осталось 400 ₽'),
    ]
    for typ, msg in notifs:
        cur.execute("""INSERT INTO notifications (user_id, type, message, is_read, created_at)
                       VALUES (%s, %s, %s, false, NOW())""",
                    (USER_ID, typ, msg))
    print(f"Notifications created: {len(notifs)}")

cur.close()
conn.close()
print("\nDone! Test data seeded successfully.")
