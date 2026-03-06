-- ═══════════════════════════════════════════════════════════
--  PinkCoin — Схема базы данных budget_db
--  PostgreSQL 18+
-- ═══════════════════════════════════════════════════════════

-- 1. users
CREATE TABLE users (
    id               SERIAL PRIMARY KEY,
    username         VARCHAR(100)  NOT NULL UNIQUE,
    email            VARCHAR(255)  NOT NULL UNIQUE,
    password_hash    VARCHAR(255)  NOT NULL,
    preferred_currency VARCHAR(10) NOT NULL DEFAULT 'RUB',
    created_at       TIMESTAMP     NOT NULL DEFAULT NOW(),
    updated_at       TIMESTAMP     NOT NULL DEFAULT NOW()
);

-- 2. accounts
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

-- 3. categories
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

-- 4. transactions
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

CREATE INDEX idx_transactions_account    ON transactions(account_id);
CREATE INDEX idx_transactions_category   ON transactions(category_id);
CREATE INDEX idx_transactions_date       ON transactions(transaction_date);
CREATE INDEX idx_transactions_type       ON transactions(type);

-- 5. budgets
CREATE TABLE budgets (
    id           SERIAL PRIMARY KEY,
    user_id      INTEGER       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    category_id  INTEGER       NOT NULL REFERENCES categories(id) ON DELETE CASCADE,
    limit_amount DECIMAL(15,2) NOT NULL CHECK (limit_amount > 0),
    month        SMALLINT      NOT NULL CHECK (month BETWEEN 1 AND 12),
    year         SMALLINT      NOT NULL,
    created_at   TIMESTAMP     NOT NULL DEFAULT NOW(),
    UNIQUE (user_id, category_id, month, year)
);

-- 6. transfers
CREATE TABLE transfers (
    id              SERIAL PRIMARY KEY,
    user_id         INTEGER       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    from_account_id INTEGER       NOT NULL REFERENCES accounts(id) ON DELETE RESTRICT,
    to_account_id   INTEGER       NOT NULL REFERENCES accounts(id) ON DELETE RESTRICT,
    amount          DECIMAL(15,2) NOT NULL CHECK (amount > 0),
    description     TEXT,
    transfer_date   DATE          NOT NULL,
    created_at      TIMESTAMP     NOT NULL DEFAULT NOW(),
    CHECK (from_account_id <> to_account_id)
);

CREATE INDEX idx_transfers_from ON transfers(from_account_id);
CREATE INDEX idx_transfers_to   ON transfers(to_account_id);
CREATE INDEX idx_transfers_date ON transfers(transfer_date);

-- 7. recurring_transactions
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

-- 8. notifications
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
