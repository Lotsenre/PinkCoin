-- ═══════════════════════════════════════════════════════════
--  PinkCoin — Объекты БД для курсовой работы
--  Триггеры (3), Хранимые процедуры (3), Представления (3)
--  + дополнительные пользователи
-- ═══════════════════════════════════════════════════════════

-- ─────────────────────────────────────────────
-- 0. Добавление пользователей (до 5+)
-- ─────────────────────────────────────────────
INSERT INTO users (username, email, password_hash, preferred_currency)
VALUES
    ('Анна', 'anna@pinkcoin.ru', '$2b$11$J9tE1wRYuZTdtwTsicpllOMZrFUpBunvObytRzokU/hAk2XCH3Y4m', 'RUB'),
    ('Дмитрий', 'dmitriy@pinkcoin.ru', '$2b$11$J9tE1wRYuZTdtwTsicpllOMZrFUpBunvObytRzokU/hAk2XCH3Y4m', 'RUB')
ON CONFLICT (username) DO NOTHING;

-- Добавим счета и категории для новых пользователей
INSERT INTO accounts (user_id, name, balance, currency, type)
SELECT u.id, 'Основная карта', 45000.00, 'RUB', 'card'
FROM users u WHERE u.username = 'Анна'
AND NOT EXISTS (SELECT 1 FROM accounts a WHERE a.user_id = u.id);

INSERT INTO accounts (user_id, name, balance, currency, type)
SELECT u.id, 'Зарплатная карта', 72000.00, 'RUB', 'card'
FROM users u WHERE u.username = 'Дмитрий'
AND NOT EXISTS (SELECT 1 FROM accounts a WHERE a.user_id = u.id);

INSERT INTO categories (user_id, name, type, color)
SELECT u.id, 'Еда', 'expense', '#FF8FAB' FROM users u WHERE u.username = 'Анна'
AND NOT EXISTS (SELECT 1 FROM categories c WHERE c.user_id = u.id AND c.name = 'Еда');

INSERT INTO categories (user_id, name, type, color)
SELECT u.id, 'Зарплата', 'income', '#66BB6A' FROM users u WHERE u.username = 'Анна'
AND NOT EXISTS (SELECT 1 FROM categories c WHERE c.user_id = u.id AND c.name = 'Зарплата');

INSERT INTO categories (user_id, name, type, color)
SELECT u.id, 'Еда', 'expense', '#FF8FAB' FROM users u WHERE u.username = 'Дмитрий'
AND NOT EXISTS (SELECT 1 FROM categories c WHERE c.user_id = u.id AND c.name = 'Еда');

INSERT INTO categories (user_id, name, type, color)
SELECT u.id, 'Зарплата', 'income', '#66BB6A' FROM users u WHERE u.username = 'Дмитрий'
AND NOT EXISTS (SELECT 1 FROM categories c WHERE c.user_id = u.id AND c.name = 'Зарплата');

-- ─────────────────────────────────────────────
-- 1. ПРЕДСТАВЛЕНИЯ (3 шт.)
-- ─────────────────────────────────────────────

-- VIEW 1: Сводка балансов пользователей (фильтр по активным счетам)
CREATE OR REPLACE VIEW v_user_balances AS
SELECT
    u.id AS user_id,
    u.username,
    a.name AS account_name,
    a.type AS account_type,
    a.balance,
    a.currency
FROM users u
JOIN accounts a ON a.user_id = u.id
WHERE a.is_active = TRUE
ORDER BY u.id, a.balance DESC;

-- VIEW 2: Расходы по категориям за текущий месяц (фильтр по дате и типу)
CREATE OR REPLACE VIEW v_monthly_expenses AS
SELECT
    u.id AS user_id,
    u.username,
    c.name AS category_name,
    c.color,
    SUM(t.amount) AS total_spent,
    COUNT(t.id) AS transaction_count,
    DATE_TRUNC('month', CURRENT_DATE) AS report_month
FROM users u
JOIN accounts a ON a.user_id = u.id
JOIN transactions t ON t.account_id = a.id
JOIN categories c ON t.category_id = c.id
WHERE t.type = 'expense'
  AND t.transaction_date >= DATE_TRUNC('month', CURRENT_DATE)
  AND t.transaction_date < DATE_TRUNC('month', CURRENT_DATE) + INTERVAL '1 month'
GROUP BY u.id, u.username, c.id, c.name, c.color
ORDER BY total_spent DESC;

-- VIEW 3: Прогресс бюджета (лимит, потрачено, остаток, процент)
CREATE OR REPLACE VIEW v_budget_progress AS
SELECT
    b.id AS budget_id,
    b.user_id,
    u.username,
    c.name AS category_name,
    b.limit_amount,
    COALESCE(spent.total, 0) AS spent_amount,
    b.limit_amount - COALESCE(spent.total, 0) AS remaining,
    ROUND(COALESCE(spent.total, 0) / b.limit_amount * 100, 1) AS percent_used,
    b.month,
    b.year
FROM budgets b
JOIN users u ON b.user_id = u.id
JOIN categories c ON b.category_id = c.id
LEFT JOIN (
    SELECT t.category_id,
           a.user_id,
           EXTRACT(MONTH FROM t.transaction_date)::INT AS m,
           EXTRACT(YEAR FROM t.transaction_date)::INT AS y,
           SUM(t.amount) AS total
    FROM transactions t
    JOIN accounts a ON t.account_id = a.id
    WHERE t.type = 'expense'
    GROUP BY t.category_id, a.user_id, m, y
) spent ON spent.category_id = b.category_id
       AND spent.user_id = b.user_id
       AND spent.m = b.month
       AND spent.y = b.year
ORDER BY percent_used DESC;

-- ─────────────────────────────────────────────
-- 2. ХРАНИМЫЕ ПРОЦЕДУРЫ / ФУНКЦИИ (3 шт.)
-- ─────────────────────────────────────────────

-- ХП 1: Ежемесячный отчёт — доходы, расходы, сальдо за указанный месяц
CREATE OR REPLACE FUNCTION sp_monthly_report(
    p_user_id INT,
    p_month INT,
    p_year INT
)
RETURNS TABLE (
    total_income NUMERIC(15,2),
    total_expense NUMERIC(15,2),
    net_balance NUMERIC(15,2),
    transaction_count BIGINT
)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT
        COALESCE(SUM(CASE WHEN t.type = 'income' THEN t.amount ELSE 0 END), 0)::NUMERIC(15,2) AS total_income,
        COALESCE(SUM(CASE WHEN t.type = 'expense' THEN t.amount ELSE 0 END), 0)::NUMERIC(15,2) AS total_expense,
        COALESCE(SUM(CASE WHEN t.type = 'income' THEN t.amount ELSE -t.amount END), 0)::NUMERIC(15,2) AS net_balance,
        COUNT(t.id) AS transaction_count
    FROM transactions t
    JOIN accounts a ON t.account_id = a.id
    WHERE a.user_id = p_user_id
      AND EXTRACT(MONTH FROM t.transaction_date) = p_month
      AND EXTRACT(YEAR FROM t.transaction_date) = p_year;
END;
$$;

-- ХП 2: Перевод средств между счетами с проверками
CREATE OR REPLACE FUNCTION sp_transfer_funds(
    p_user_id INT,
    p_from_account_id INT,
    p_to_account_id INT,
    p_amount NUMERIC(15,2),
    p_description TEXT DEFAULT NULL
)
RETURNS TEXT
LANGUAGE plpgsql AS $$
DECLARE
    v_from_balance NUMERIC(15,2);
    v_from_user INT;
    v_to_user INT;
BEGIN
    -- Проверка: счета принадлежат пользователю
    SELECT user_id, balance INTO v_from_user, v_from_balance
    FROM accounts WHERE id = p_from_account_id AND is_active = TRUE;

    SELECT user_id INTO v_to_user
    FROM accounts WHERE id = p_to_account_id AND is_active = TRUE;

    IF v_from_user IS NULL OR v_to_user IS NULL THEN
        RETURN 'ОШИБКА: Один из счетов не найден или деактивирован';
    END IF;

    IF v_from_user <> p_user_id OR v_to_user <> p_user_id THEN
        RETURN 'ОШИБКА: Оба счёта должны принадлежать пользователю';
    END IF;

    IF p_amount <= 0 THEN
        RETURN 'ОШИБКА: Сумма перевода должна быть положительной';
    END IF;

    IF v_from_balance < p_amount THEN
        RETURN 'ОШИБКА: Недостаточно средств (баланс: ' || v_from_balance || ')';
    END IF;

    -- Выполняем перевод
    UPDATE accounts SET balance = balance - p_amount WHERE id = p_from_account_id;
    UPDATE accounts SET balance = balance + p_amount WHERE id = p_to_account_id;

    INSERT INTO transfers (user_id, from_account_id, to_account_id, amount, description, transfer_date)
    VALUES (p_user_id, p_from_account_id, p_to_account_id, p_amount, p_description, CURRENT_DATE);

    RETURN 'OK: Переведено ' || p_amount || ' со счёта #' || p_from_account_id || ' на счёт #' || p_to_account_id;
END;
$$;

-- ХП 3: Обработка регулярных платежей (создаёт транзакции по расписанию)
CREATE OR REPLACE FUNCTION sp_process_recurring()
RETURNS TABLE (
    processed_id INT,
    description TEXT,
    amount NUMERIC(15,2),
    next_execution DATE
)
LANGUAGE plpgsql AS $$
DECLARE
    rec RECORD;
    v_new_next DATE;
BEGIN
    FOR rec IN
        SELECT * FROM recurring_transactions
        WHERE is_active = TRUE AND next_date <= CURRENT_DATE
    LOOP
        -- Создаём транзакцию
        INSERT INTO transactions (account_id, category_id, type, amount, description, transaction_date)
        VALUES (rec.account_id, rec.category_id, rec.type, rec.amount,
                'Авто: ' || COALESCE(rec.description, 'Регулярный платёж'), CURRENT_DATE);

        -- Обновляем баланс счёта
        IF rec.type = 'income' THEN
            UPDATE accounts SET balance = balance + rec.amount WHERE id = rec.account_id;
        ELSE
            UPDATE accounts SET balance = balance - rec.amount WHERE id = rec.account_id;
        END IF;

        -- Вычисляем следующую дату
        v_new_next := CASE rec.frequency
            WHEN 'daily'   THEN rec.next_date + INTERVAL '1 day'
            WHEN 'weekly'  THEN rec.next_date + INTERVAL '1 week'
            WHEN 'monthly' THEN rec.next_date + INTERVAL '1 month'
            WHEN 'yearly'  THEN rec.next_date + INTERVAL '1 year'
        END;

        UPDATE recurring_transactions SET next_date = v_new_next WHERE id = rec.id;

        processed_id := rec.id;
        description := rec.description;
        amount := rec.amount;
        next_execution := v_new_next;
        RETURN NEXT;
    END LOOP;
END;
$$;

-- ─────────────────────────────────────────────
-- 3. ТРИГГЕРЫ (3 шт.)
-- ─────────────────────────────────────────────

-- Триггер 1: Автообновление баланса счёта при добавлении/удалении транзакции
CREATE OR REPLACE FUNCTION fn_update_account_balance()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        IF NEW.type = 'income' THEN
            UPDATE accounts SET balance = balance + NEW.amount WHERE id = NEW.account_id;
        ELSE
            UPDATE accounts SET balance = balance - NEW.amount WHERE id = NEW.account_id;
        END IF;
        RETURN NEW;
    ELSIF TG_OP = 'DELETE' THEN
        IF OLD.type = 'income' THEN
            UPDATE accounts SET balance = balance - OLD.amount WHERE id = OLD.account_id;
        ELSE
            UPDATE accounts SET balance = balance + OLD.amount WHERE id = OLD.account_id;
        END IF;
        RETURN OLD;
    END IF;
    RETURN NULL;
END;
$$;

CREATE OR REPLACE TRIGGER trg_update_balance
AFTER INSERT OR DELETE ON transactions
FOR EACH ROW EXECUTE FUNCTION fn_update_account_balance();

-- Триггер 2: Уведомление при превышении бюджета
CREATE OR REPLACE FUNCTION fn_check_budget_limit()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_budget RECORD;
    v_spent NUMERIC(15,2);
    v_user_id INT;
BEGIN
    -- Определяем пользователя через счёт
    SELECT user_id INTO v_user_id FROM accounts WHERE id = NEW.account_id;

    -- Проверяем бюджеты по категории транзакции
    FOR v_budget IN
        SELECT b.id, b.limit_amount, c.name AS cat_name
        FROM budgets b
        JOIN categories c ON b.category_id = c.id
        WHERE b.user_id = v_user_id
          AND b.category_id = NEW.category_id
          AND b.month = EXTRACT(MONTH FROM NEW.transaction_date)
          AND b.year = EXTRACT(YEAR FROM NEW.transaction_date)
    LOOP
        -- Считаем сумму расходов за месяц по этой категории
        SELECT COALESCE(SUM(t.amount), 0) INTO v_spent
        FROM transactions t
        JOIN accounts a ON t.account_id = a.id
        WHERE a.user_id = v_user_id
          AND t.category_id = NEW.category_id
          AND t.type = 'expense'
          AND EXTRACT(MONTH FROM t.transaction_date) = EXTRACT(MONTH FROM NEW.transaction_date)
          AND EXTRACT(YEAR FROM t.transaction_date) = EXTRACT(YEAR FROM NEW.transaction_date);

        -- Если превышен лимит — создаём уведомление
        IF v_spent > v_budget.limit_amount THEN
            INSERT INTO notifications (user_id, budget_id, type, message)
            VALUES (v_user_id, v_budget.id, 'budget_exceeded',
                    'Бюджет по категории "' || v_budget.cat_name || '" превышен! Лимит: ' ||
                    v_budget.limit_amount || ', потрачено: ' || v_spent);
        -- Если потрачено > 80% — предупреждение
        ELSIF v_spent > v_budget.limit_amount * 0.8 THEN
            INSERT INTO notifications (user_id, budget_id, type, message)
            VALUES (v_user_id, v_budget.id, 'budget_warning',
                    'Внимание: по категории "' || v_budget.cat_name || '" потрачено ' ||
                    ROUND(v_spent / v_budget.limit_amount * 100) || '% бюджета');
        END IF;
    END LOOP;

    RETURN NEW;
END;
$$;

CREATE OR REPLACE TRIGGER trg_check_budget
AFTER INSERT ON transactions
FOR EACH ROW
WHEN (NEW.type = 'expense')
EXECUTE FUNCTION fn_check_budget_limit();

-- Триггер 3: Автообновление поля updated_at у пользователя
CREATE OR REPLACE FUNCTION fn_user_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$;

CREATE OR REPLACE TRIGGER trg_user_updated_at
BEFORE UPDATE ON users
FOR EACH ROW EXECUTE FUNCTION fn_user_updated_at();

-- ─────────────────────────────────────────────
-- Готово!
-- ─────────────────────────────────────────────
