# 🗄️ DATABASE.md — Схема базы данных BudgetApp

> СУБД: **PostgreSQL 16**
> ORM: **Entity Framework Core 8 + Npgsql**
> База данных: `budget_db`

---

## 📊 Диаграмма связей (ERD)

```
┌─────────────┐       ┌──────────────────┐       ┌─────────────────┐
│    users    │──────<│    accounts      │──────<│  transactions   │
└─────────────┘  1:N  └──────────────────┘  1:N  └─────────────────┘
       │                      │  │                        │
       │  1:N              1:N│  │1:N               N:1   │
       ↓                      ↓  ↓                        ↓
┌─────────────┐       ┌──────────────────┐       ┌─────────────────┐
│  categories │──────<│    transfers     │       │   categories    │
└─────────────┘  1:N  └──────────────────┘       └─────────────────┘
       │
       │  1:N                  1:N                     1:N
       ↓                        ↓                       ↓
┌─────────────┐       ┌──────────────────┐    ┌──────────────────────┐
│   budgets   │       │  notifications   │    │ recurring_transactions│
└─────────────┘       └──────────────────┘    └──────────────────────┘
```

---

## 📋 Таблицы

---

### 1. `users` — Пользователи

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `username` | `VARCHAR(100)` | NOT NULL, UNIQUE | Имя пользователя |
| `email` | `VARCHAR(255)` | NOT NULL, UNIQUE | Email |
| `password_hash` | `VARCHAR(255)` | NOT NULL | Хэш пароля (BCrypt) |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата регистрации |
| `updated_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата обновления |

```sql
CREATE TABLE users (
    id           SERIAL PRIMARY KEY,
    username     VARCHAR(100)  NOT NULL UNIQUE,
    email        VARCHAR(255)  NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    created_at   TIMESTAMP     NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMP     NOT NULL DEFAULT NOW()
);
```

---

### 2. `accounts` — Счета / Кошельки

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `user_id` | `INTEGER` | NOT NULL, FK → users.id | Владелец счёта |
| `name` | `VARCHAR(100)` | NOT NULL | Название (напр. «Карта Сбер») |
| `balance` | `DECIMAL(15,2)` | NOT NULL, DEFAULT 0 | Текущий баланс |
| `currency` | `VARCHAR(10)` | NOT NULL, DEFAULT 'RUB' | Валюта |
| `type` | `VARCHAR(20)` | NOT NULL | Тип: `cash`, `card`, `bank`, `savings` |
| `is_active` | `BOOLEAN` | NOT NULL, DEFAULT TRUE | Архивирован ли счёт |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата создания |

```sql
CREATE TABLE accounts (
    id         SERIAL PRIMARY KEY,
    user_id    INTEGER        NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    name       VARCHAR(100)   NOT NULL,
    balance    DECIMAL(15,2)  NOT NULL DEFAULT 0,
    currency   VARCHAR(10)    NOT NULL DEFAULT 'RUB',
    type       VARCHAR(20)    NOT NULL CHECK (type IN ('cash','card','bank','savings')),
    is_active  BOOLEAN        NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP      NOT NULL DEFAULT NOW()
);
```

---

### 3. `categories` — Категории

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `user_id` | `INTEGER` | NOT NULL, FK → users.id | Владелец категории |
| `name` | `VARCHAR(100)` | NOT NULL | Название (напр. «Еда», «Зарплата») |
| `type` | `VARCHAR(10)` | NOT NULL | Тип: `income` или `expense` |
| `color` | `VARCHAR(7)` | NOT NULL, DEFAULT '#FF8FAB' | HEX-цвет для UI |
| `icon` | `VARCHAR(50)` | NULL | Название иконки (MaterialDesign) |
| `is_active` | `BOOLEAN` | NOT NULL, DEFAULT TRUE | Архивирована ли |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата создания |

```sql
CREATE TABLE categories (
    id         SERIAL PRIMARY KEY,
    user_id    INTEGER      NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    name       VARCHAR(100) NOT NULL,
    type       VARCHAR(10)  NOT NULL CHECK (type IN ('income','expense')),
    color      VARCHAR(7)   NOT NULL DEFAULT '#FF8FAB',
    icon       VARCHAR(50),
    is_active  BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP    NOT NULL DEFAULT NOW()
);
```

**Примеры стандартных категорий:**

| Тип | Категории |
|---|---|
| `expense` | Еда, Транспорт, ЖКХ, Одежда, Развлечения, Здоровье, Образование, Связь |
| `income` | Зарплата, Фриланс, Подарок, Кэшбэк, Инвестиции |

---

### 4. `transactions` — Транзакции

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `account_id` | `INTEGER` | NOT NULL, FK → accounts.id | Счёт |
| `category_id` | `INTEGER` | NOT NULL, FK → categories.id | Категория |
| `type` | `VARCHAR(10)` | NOT NULL | Тип: `income` или `expense` |
| `amount` | `DECIMAL(15,2)` | NOT NULL, CHECK > 0 | Сумма (всегда положительная) |
| `description` | `TEXT` | NULL | Описание / комментарий |
| `transaction_date` | `DATE` | NOT NULL | Дата операции |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата записи в систему |
| `updated_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата изменения |

```sql
CREATE TABLE transactions (
    id               SERIAL PRIMARY KEY,
    account_id       INTEGER       NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    category_id      INTEGER       NOT NULL REFERENCES categories(id),
    type             VARCHAR(10)   NOT NULL CHECK (type IN ('income','expense')),
    amount           DECIMAL(15,2) NOT NULL CHECK (amount > 0),
    description      TEXT,
    transaction_date DATE          NOT NULL,
    created_at       TIMESTAMP     NOT NULL DEFAULT NOW(),
    updated_at       TIMESTAMP     NOT NULL DEFAULT NOW()
);

-- Индексы для быстрой фильтрации
CREATE INDEX idx_transactions_account    ON transactions(account_id);
CREATE INDEX idx_transactions_category   ON transactions(category_id);
CREATE INDEX idx_transactions_date       ON transactions(transaction_date);
CREATE INDEX idx_transactions_type       ON transactions(type);
```

---

### 5. `budgets` — Бюджетные лимиты

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `user_id` | `INTEGER` | NOT NULL, FK → users.id | Пользователь |
| `category_id` | `INTEGER` | NOT NULL, FK → categories.id | Категория расходов |
| `limit_amount` | `DECIMAL(15,2)` | NOT NULL, CHECK > 0 | Лимит на месяц |
| `month` | `SMALLINT` | NOT NULL, CHECK 1–12 | Месяц (1-12) |
| `year` | `SMALLINT` | NOT NULL | Год |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата создания |

```sql
CREATE TABLE budgets (
    id           SERIAL PRIMARY KEY,
    user_id      INTEGER       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    category_id  INTEGER       NOT NULL REFERENCES categories(id) ON DELETE CASCADE,
    limit_amount DECIMAL(15,2) NOT NULL CHECK (limit_amount > 0),
    month        SMALLINT      NOT NULL CHECK (month BETWEEN 1 AND 12),
    year         SMALLINT      NOT NULL,
    created_at   TIMESTAMP     NOT NULL DEFAULT NOW(),
    UNIQUE (user_id, category_id, month, year)  -- один лимит на категорию в месяц
);
```

---

### 6. `transfers` — Переводы между счетами

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `user_id` | `INTEGER` | NOT NULL, FK → users.id | Пользователь |
| `from_account_id` | `INTEGER` | NOT NULL, FK → accounts.id | Счёт-источник |
| `to_account_id` | `INTEGER` | NOT NULL, FK → accounts.id | Счёт-назначение |
| `amount` | `DECIMAL(15,2)` | NOT NULL, CHECK > 0 | Сумма перевода |
| `description` | `TEXT` | NULL | Комментарий |
| `transfer_date` | `DATE` | NOT NULL | Дата перевода |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата записи |

```sql
CREATE TABLE transfers (
    id              SERIAL PRIMARY KEY,
    user_id         INTEGER       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    from_account_id INTEGER       NOT NULL REFERENCES accounts(id),
    to_account_id   INTEGER       NOT NULL REFERENCES accounts(id),
    amount          DECIMAL(15,2) NOT NULL CHECK (amount > 0),
    description     TEXT,
    transfer_date   DATE          NOT NULL,
    created_at      TIMESTAMP     NOT NULL DEFAULT NOW(),
    CHECK (from_account_id <> to_account_id)  -- нельзя переводить на тот же счёт
);

CREATE INDEX idx_transfers_from ON transfers(from_account_id);
CREATE INDEX idx_transfers_to   ON transfers(to_account_id);
CREATE INDEX idx_transfers_date ON transfers(transfer_date);
```

---

### 7. `recurring_transactions` — Шаблоны регулярных операций

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `user_id` | `INTEGER` | NOT NULL, FK → users.id | Пользователь |
| `account_id` | `INTEGER` | NOT NULL, FK → accounts.id | Счёт |
| `category_id` | `INTEGER` | NOT NULL, FK → categories.id | Категория |
| `type` | `VARCHAR(10)` | NOT NULL | `income` или `expense` |
| `amount` | `DECIMAL(15,2)` | NOT NULL, CHECK > 0 | Сумма |
| `description` | `TEXT` | NULL | Описание (напр. «Аренда») |
| `frequency` | `VARCHAR(20)` | NOT NULL | Частота: `daily`, `weekly`, `monthly`, `yearly` |
| `day_of_month` | `SMALLINT` | NULL, CHECK 1–31 | День месяца для monthly |
| `next_date` | `DATE` | NOT NULL | Следующая дата выполнения |
| `is_active` | `BOOLEAN` | NOT NULL, DEFAULT TRUE | Активен ли шаблон |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата создания |

```sql
CREATE TABLE recurring_transactions (
    id            SERIAL PRIMARY KEY,
    user_id       INTEGER       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    account_id    INTEGER       NOT NULL REFERENCES accounts(id),
    category_id   INTEGER       NOT NULL REFERENCES categories(id),
    type          VARCHAR(10)   NOT NULL CHECK (type IN ('income','expense')),
    amount        DECIMAL(15,2) NOT NULL CHECK (amount > 0),
    description   TEXT,
    frequency     VARCHAR(20)   NOT NULL CHECK (frequency IN ('daily','weekly','monthly','yearly')),
    day_of_month  SMALLINT               CHECK (day_of_month BETWEEN 1 AND 31),
    next_date     DATE          NOT NULL,
    is_active     BOOLEAN       NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMP     NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_recurring_next_date ON recurring_transactions(next_date);
CREATE INDEX idx_recurring_user      ON recurring_transactions(user_id);
```

---

### 8. `notifications` — Уведомления

| Колонка | Тип | Ограничения | Описание |
|---|---|---|---|
| `id` | `SERIAL` | PRIMARY KEY | Уникальный ID |
| `user_id` | `INTEGER` | NOT NULL, FK → users.id | Пользователь |
| `budget_id` | `INTEGER` | NULL, FK → budgets.id | Связанный бюджет (если есть) |
| `type` | `VARCHAR(50)` | NOT NULL | Тип: `budget_warning`, `budget_exceeded`, `recurring_due` |
| `message` | `TEXT` | NOT NULL | Текст уведомления |
| `is_read` | `BOOLEAN` | NOT NULL, DEFAULT FALSE | Прочитано ли |
| `created_at` | `TIMESTAMP` | NOT NULL, DEFAULT NOW() | Дата создания |

```sql
CREATE TABLE notifications (
    id         SERIAL PRIMARY KEY,
    user_id    INTEGER     NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    budget_id  INTEGER              REFERENCES budgets(id) ON DELETE SET NULL,
    type       VARCHAR(50) NOT NULL CHECK (type IN ('budget_warning','budget_exceeded','recurring_due')),
    message    TEXT        NOT NULL,
    is_read    BOOLEAN     NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP   NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_notifications_user    ON notifications(user_id);
CREATE INDEX idx_notifications_is_read ON notifications(is_read);
```

---

## 🔗 Связи между таблицами

| Таблица | Внешний ключ | Ссылается на | Тип связи |
|---|---|---|---|
| `accounts` | `user_id` | `users.id` | N:1 |
| `categories` | `user_id` | `users.id` | N:1 |
| `transactions` | `account_id` | `accounts.id` | N:1 |
| `transactions` | `category_id` | `categories.id` | N:1 |
| `budgets` | `user_id` | `users.id` | N:1 |
| `budgets` | `category_id` | `categories.id` | N:1 |
| `transfers` | `user_id` | `users.id` | N:1 |
| `transfers` | `from_account_id` | `accounts.id` | N:1 |
| `transfers` | `to_account_id` | `accounts.id` | N:1 |
| `recurring_transactions` | `user_id` | `users.id` | N:1 |
| `recurring_transactions` | `account_id` | `accounts.id` | N:1 |
| `recurring_transactions` | `category_id` | `categories.id` | N:1 |
| `notifications` | `user_id` | `users.id` | N:1 |
| `notifications` | `budget_id` | `budgets.id` | N:1 (nullable) |

---

## 🧩 Модели C# (Entity Framework Core)

### `User.cs`
```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}
```

### `Account.cs`
```csharp
public class Account
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; } = 0;
    public string Currency { get; set; } = "RUB";
    public string Type { get; set; } = "card"; // cash, card, bank, savings
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
```

### `Category.cs`
```csharp
public class Category
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "expense"; // income, expense
    public string Color { get; set; } = "#FF8FAB";
    public string? Icon { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}
```

### `Transaction.cs`
```csharp
public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public int CategoryId { get; set; }
    public string Type { get; set; } = "expense"; // income, expense
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateOnly TransactionDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Account Account { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
```

### `Budget.cs`
```csharp
public class Budget
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public decimal LimitAmount { get; set; }
    public short Month { get; set; }
    public short Year { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
```

### `Transfer.cs`
```csharp
public class Transfer
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateOnly TransferDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Account FromAccount { get; set; } = null!;
    public Account ToAccount { get; set; } = null!;
}
```

### `RecurringTransaction.cs`
```csharp
public class RecurringTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AccountId { get; set; }
    public int CategoryId { get; set; }
    public string Type { get; set; } = "expense";
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string Frequency { get; set; } = "monthly"; // daily, weekly, monthly, yearly
    public short? DayOfMonth { get; set; }
    public DateOnly NextDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
```

### `Notification.cs`
```csharp
public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? BudgetId { get; set; }
    public string Type { get; set; } = string.Empty; // budget_warning, budget_exceeded, recurring_due
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Budget? Budget { get; set; }
}
```

---

## 🔧 AppDbContext.cs

```csharp
public class AppDbContext : DbContext
{
    public DbSet<User>                  Users                  { get; set; }
    public DbSet<Account>               Accounts               { get; set; }
    public DbSet<Category>              Categories             { get; set; }
    public DbSet<Transaction>           Transactions           { get; set; }
    public DbSet<Budget>                Budgets                { get; set; }
    public DbSet<Transfer>              Transfers              { get; set; }
    public DbSet<RecurringTransaction>  RecurringTransactions  { get; set; }
    public DbSet<Notification>          Notifications          { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Budget: уникальный лимит на категорию в месяц
        modelBuilder.Entity<Budget>()
            .HasIndex(b => new { b.UserId, b.CategoryId, b.Month, b.Year })
            .IsUnique();

        // Точность для денежных полей
        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasPrecision(15, 2);

        modelBuilder.Entity<Account>()
            .Property(a => a.Balance)
            .HasPrecision(15, 2);

        modelBuilder.Entity<Budget>()
            .Property(b => b.LimitAmount)
            .HasPrecision(15, 2);

        modelBuilder.Entity<Transfer>()
            .Property(t => t.Amount)
            .HasPrecision(15, 2);

        // Transfer: два FK на accounts — нужно указать явно
        modelBuilder.Entity<Transfer>()
            .HasOne(t => t.FromAccount)
            .WithMany()
            .HasForeignKey(t => t.FromAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transfer>()
            .HasOne(t => t.ToAccount)
            .WithMany()
            .HasForeignKey(t => t.ToAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecurringTransaction>()
            .Property(r => r.Amount)
            .HasPrecision(15, 2);
    }
}
```

---

## 📊 Полезные SQL-запросы

### Баланс за текущий месяц
```sql
SELECT
    SUM(CASE WHEN type = 'income'  THEN amount ELSE 0 END) AS total_income,
    SUM(CASE WHEN type = 'expense' THEN amount ELSE 0 END) AS total_expense
FROM transactions t
JOIN accounts a ON t.account_id = a.id
WHERE a.user_id = :userId
  AND EXTRACT(MONTH FROM transaction_date) = EXTRACT(MONTH FROM NOW())
  AND EXTRACT(YEAR  FROM transaction_date) = EXTRACT(YEAR  FROM NOW());
```

### Расходы по категориям за месяц
```sql
SELECT c.name, c.color, SUM(t.amount) AS total
FROM transactions t
JOIN categories c ON t.category_id = c.id
JOIN accounts a   ON t.account_id  = a.id
WHERE a.user_id = :userId
  AND t.type = 'expense'
  AND t.transaction_date >= DATE_TRUNC('month', NOW())
GROUP BY c.id, c.name, c.color
ORDER BY total DESC;
```

### Прогресс бюджета по категории
```sql
SELECT
    b.limit_amount,
    COALESCE(SUM(t.amount), 0) AS spent,
    b.limit_amount - COALESCE(SUM(t.amount), 0) AS remaining
FROM budgets b
LEFT JOIN transactions t ON t.category_id = b.category_id
    AND EXTRACT(MONTH FROM t.transaction_date) = b.month
    AND EXTRACT(YEAR  FROM t.transaction_date) = b.year
    AND t.type = 'expense'
WHERE b.user_id = :userId AND b.month = :month AND b.year = :year
GROUP BY b.id, b.limit_amount;
```

### Непрочитанные уведомления пользователя
```sql
SELECT id, type, message, created_at
FROM notifications
WHERE user_id = :userId AND is_read = FALSE
ORDER BY created_at DESC;
```

### Регулярные операции, которые нужно выполнить сегодня
```sql
SELECT * FROM recurring_transactions
WHERE user_id = :userId
  AND is_active = TRUE
  AND next_date <= CURRENT_DATE;
```

---

## 🗂️ Связанные файлы

- [`README.md`](./README.md) — документация проекта, стек, структура, функционал
