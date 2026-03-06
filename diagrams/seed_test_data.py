"""Seed test data for screenshots"""
import subprocess
import os

PSQL = r"C:\Program Files\PostgreSQL\18\bin\psql.exe"
os.environ["PGPASSWORD"] = "root"

def run_sql(sql):
    result = subprocess.run(
        [PSQL, "-U", "postgres", "-d", "budget_db", "-h", "localhost", "-c", sql],
        capture_output=True, text=True, encoding="utf-8"
    )
    if result.returncode != 0:
        print(f"ERROR: {result.stderr.strip()}")
    else:
        print(f"OK: {result.stdout.strip()[:100]}")

# Get test user id
run_sql("SELECT id FROM users WHERE email='test@pinkcoin.ru';")

# Accounts
run_sql("""
INSERT INTO accounts (user_id, name, balance, currency, type, is_active, created_at)
VALUES
(3, 'Основная карта', 45230.50, 'RUB', 'card', true, NOW()),
(3, 'Наличные', 5600.00, 'RUB', 'cash', true, NOW()),
(3, 'Сберегательный', 120000.00, 'RUB', 'savings', true, NOW())
ON CONFLICT DO NOTHING;
""")

# Categories
cats = [
    (3, 'Зарплата', 'income', '#4CAF50', 'Wallet'),
    (3, 'Фриланс', 'income', '#66BB6A', 'Laptop'),
    (3, 'Продукты', 'expense', '#FF8FAB', 'ShoppingCart'),
    (3, 'Транспорт', 'expense', '#FFB3C6', 'Car'),
    (3, 'Развлечения', 'expense', '#E882B4', 'Movie'),
    (3, 'Коммунальные', 'expense', '#C06090', 'Home'),
    (3, 'Одежда', 'expense', '#FF6B8A', 'Hanger'),
    (3, 'Здоровье', 'expense', '#F48FB1', 'Heart'),
]
for uid, name, typ, color, icon in cats:
    run_sql(f"INSERT INTO categories (user_id, name, type, color, icon, is_active, created_at) VALUES ({uid}, '{name}', '{typ}', '{color}', '{icon}', true, NOW()) ON CONFLICT DO NOTHING;")

# Get account and category IDs
run_sql("SELECT id, name FROM accounts WHERE user_id=3;")
run_sql("SELECT id, name FROM categories WHERE user_id=3;")
