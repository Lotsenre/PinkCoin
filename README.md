# 💰 BudgetApp — Desktop-приложение для контроля персонального бюджета

> **Тема курсовой работы:** Разработка desktop-приложения для контроля персонального бюджета с использованием C#

---

## 📋 Описание проекта

BudgetApp — настольное приложение для Windows, позволяющее пользователю вести учёт личных финансов: фиксировать доходы и расходы, распределять транзакции по категориям, устанавливать бюджетные лимиты на месяц и анализировать финансовую статистику с помощью графиков и отчётов.

---

## 🛠️ Технологический стек

| Компонент | Технология | Версия |
|---|---|---|
| Язык программирования | C# | 12 |
| Платформа | .NET | 8.0 |
| UI-фреймворк | WPF (Windows Presentation Foundation) | .NET 8 |
| Паттерн архитектуры | MVVM | — |
| База данных | PostgreSQL | 16 |
| ORM | Entity Framework Core | 8.x |
| EF Provider | Npgsql.EntityFrameworkCore.PostgreSQL | 8.x |
| DI-контейнер | Microsoft.Extensions.DependencyInjection | 8.x |
| MVVM-инфраструктура | CommunityToolkit.Mvvm | 8.x |
| Графики | LiveChartsCore.SkiaSharpView.WPF | 2.x |
| UI-компоненты | MaterialDesignThemes | 5.x |
| Хэширование паролей | BCrypt.Net-Next | 4.x |
| Миграции БД | EF Core Migrations | — |

---

## 🏗️ Архитектура — MVVM

```
Представление (View)       ← XAML, UserControl, Window
        ↕ привязки (Binding)
ViewModel                  ← логика UI, команды, состояние
        ↕ вызовы сервисов
Сервисы (Services)         ← бизнес-логика
        ↕ репозитории
Данные (EF Core + PostgreSQL)
```

**Принципы:**
- View не содержит логики — только привязки к ViewModel
- ViewModel не знает о View
- Сервисы инжектируются через конструктор (DI)
- Все операции с БД — только через EF Core DbContext

---

## 📁 Структура проекта

```
BudgetApp/
├── BudgetApp.sln
└── BudgetApp/
    ├── App.xaml                        # Точка входа, регистрация DI
    ├── App.xaml.cs
    ├── appsettings.json                # Строка подключения к БД
    │
    ├── Models/                         # Модели данных (сущности EF)
    │   ├── User.cs
    │   ├── Account.cs
    │   ├── Category.cs
    │   ├── Transaction.cs
    │   ├── Budget.cs
    │   ├── Transfer.cs
    │   ├── RecurringTransaction.cs
    │   └── Notification.cs
    │
    ├── Data/                           # Контекст БД и миграции
    │   ├── AppDbContext.cs
    │   └── Migrations/
    │
    ├── Services/                       # Бизнес-логика
    │   ├── Interfaces/
    │   │   ├── IAuthService.cs
    │   │   ├── IAccountService.cs
    │   │   ├── ITransactionService.cs
    │   │   ├── ICategoryService.cs
    │   │   ├── IBudgetService.cs
    │   │   ├── ITransferService.cs
    │   │   ├── IRecurringService.cs
    │   │   ├── INotificationService.cs
    │   │   └── IReportService.cs
    │   ├── AuthService.cs
    │   ├── AccountService.cs
    │   ├── TransactionService.cs
    │   ├── CategoryService.cs
    │   ├── BudgetService.cs
    │   ├── TransferService.cs
    │   ├── RecurringService.cs
    │   ├── NotificationService.cs
    │   └── ReportService.cs
    │
    ├── ViewModels/                     # MVVM — ViewModels
    │   ├── Base/
    │   │   └── BaseViewModel.cs
    │   ├── Auth/
    │   │   ├── LoginViewModel.cs
    │   │   └── RegisterViewModel.cs
    │   ├── MainViewModel.cs
    │   ├── DashboardViewModel.cs
    │   ├── AccountsViewModel.cs
    │   ├── TransactionsViewModel.cs
    │   ├── TransfersViewModel.cs
    │   ├── CategoriesViewModel.cs
    │   ├── BudgetViewModel.cs
    │   ├── RecurringViewModel.cs
    │   ├── NotificationsViewModel.cs
    │   ├── ReportsViewModel.cs
    │   └── SettingsViewModel.cs
    │
    ├── Views/                          # XAML — страницы и окна
    │   ├── Auth/
    │   │   ├── LoginWindow.xaml
    │   │   └── RegisterWindow.xaml
    │   ├── MainWindow.xaml
    │   ├── Pages/
    │   │   ├── DashboardPage.xaml
    │   │   ├── AccountsPage.xaml
    │   │   ├── TransactionsPage.xaml
    │   │   ├── TransfersPage.xaml
    │   │   ├── CategoriesPage.xaml
    │   │   ├── BudgetPage.xaml
    │   │   ├── RecurringPage.xaml
    │   │   ├── NotificationsPage.xaml
    │   │   ├── ReportsPage.xaml
    │   │   └── SettingsPage.xaml
    │   └── Dialogs/
    │       ├── AddTransactionDialog.xaml
    │       ├── AddAccountDialog.xaml
    │       ├── AddTransferDialog.xaml
    │       ├── AddCategoryDialog.xaml
    │       ├── AddRecurringDialog.xaml
    │       └── SetBudgetDialog.xaml
    │
    ├── Converters/                     # Value Converters для XAML
    │   ├── AmountColorConverter.cs
    │   ├── TransactionTypeConverter.cs
    │   ├── BoolToVisibilityConverter.cs
    │   ├── PercentageConverter.cs
    │   └── DateFormatConverter.cs
    │
    └── Resources/                      # Стили и ресурсы
        ├── Styles/
        │   ├── Colors.xaml
        │   ├── Buttons.xaml
        │   ├── DataGrid.xaml
        │   └── ProgressBar.xaml
        └── Icons/
```

---

## ⚙️ Функциональные требования

### 1. Авторизация и регистрация
- Экран входа: логин + пароль, сохранение сессии
- Экран регистрации: имя пользователя, email, пароль с подтверждением
- Хэширование пароля через BCrypt
- Валидация полей с отображением ошибок
- Выход из аккаунта

### 2. Управление счетами
- Просмотр всех счетов с текущим балансом
- Создание счёта: название, тип (наличные / карта / банк / накопления), начальный баланс, валюта
- Редактирование и архивирование счёта
- Автоматический пересчёт баланса при добавлении/удалении транзакций

### 3. Управление транзакциями
- Добавление дохода / расхода: сумма, счёт, категория, дата, описание
- Редактирование и удаление транзакций
- Фильтрация по дате, типу (доход/расход), категории, счёту
- Поиск по описанию
- Сортировка по дате, сумме
- Пагинация списка

### 4. Переводы между счетами
- Перевод суммы с одного счёта на другой
- Автоматическое списание с `from_account` и зачисление на `to_account`
- История переводов с фильтром по дате
- Переводы не попадают в статистику доходов/расходов

### 5. Управление категориями
- Создание пользовательских категорий (отдельно для доходов и расходов)
- Назначение цвета и иконки из набора MaterialDesign
- Редактирование и архивирование категорий
- Отображение суммы транзакций по каждой категории за текущий месяц

### 6. Бюджет и лимиты
- Установка лимита расходов по категории на выбранный месяц
- Визуальный прогресс-бар (потрачено / лимит) с цветовой индикацией
- Автоматическое создание уведомления при достижении 80% лимита
- Автоматическое создание уведомления при превышении 100% лимита
- Просмотр и копирование бюджета предыдущего месяца

### 7. Регулярные операции
- Создание шаблона: тип, сумма, счёт, категория, частота (ежедневно / еженедельно / ежемесячно / ежегодно), день месяца
- Список активных регулярных операций
- При запуске приложения — автоматическая проверка и создание просроченных операций
- Включение / отключение и удаление шаблона

### 8. Уведомления
- Панель всех уведомлений с индикатором непрочитанных
- Типы: превышение 80% бюджета, превышение 100% бюджета, напоминание о регулярной операции
- Отметка одного или всех уведомлений как прочитанных
- Удаление уведомлений

### 9. Дашборд (главный экран)
- Карточки: общий баланс всех счетов, итого доходов за месяц, итого расходов, экономия
- Последние 5 транзакций
- Круговая диаграмма расходов по категориям за текущий месяц
- Индикаторы бюджетов, приближающихся к лимиту
- Счётчик непрочитанных уведомлений в шапке

### 10. Графики и отчёты
- Линейный график динамики доходов и расходов по месяцам (за год)
- Круговая диаграмма расходов по категориям за выбранный период
- Столбчатая диаграмма сравнения месяцев
- Сводная таблица: доходы, расходы, баланс по месяцам
- Выбор произвольного периода для отчёта
- Экспорт отчёта в CSV

### 11. Настройки
- Смена имени пользователя и email
- Смена пароля
- Выбор валюты по умолчанию
- Управление списком счетов (активировать / архивировать)

---

## 📦 NuGet-пакеты

```xml
<!-- BudgetApp.csproj -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.*" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.*" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.*" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.*" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.*" />
<PackageReference Include="LiveChartsCore.SkiaSharpView.WPF" Version="2.*" />
<PackageReference Include="MaterialDesignThemes" Version="5.*" />
<PackageReference Include="BCrypt.Net-Next" Version="4.*" />
<PackageReference Include="CsvHelper" Version="33.*" />
```

---

## 🚀 Установка и запуск

### Требования
- Windows 10 / 11
- .NET 8 SDK
- PostgreSQL 16+
- Visual Studio 2022 / Rider

### Шаги

1. **Клонировать репозиторий**
```bash
git clone https://github.com/yourname/BudgetApp.git
cd BudgetApp
```

2. **Настроить строку подключения** в `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=budget_db;Username=postgres;Password=yourpassword"
  }
}
```

3. **Применить миграции EF Core**:
```bash
dotnet ef database update
```

4. **Запустить проект**:
```bash
dotnet run
```

---

## 🖥️ Экраны приложения

| # | Экран | Описание |
|---|---|---|
| — | **LoginWindow** | Вход в аккаунт |
| — | **RegisterWindow** | Регистрация нового пользователя |
| 1 | **Dashboard** | Главная — балансы, диаграмма, последние операции |
| 2 | **Accounts** | Список счетов, создание и редактирование |
| 3 | **Transactions** | Все транзакции с фильтрами и поиском |
| 4 | **Transfers** | Переводы между счетами |
| 5 | **Categories** | Управление категориями |
| 6 | **Budget** | Лимиты по категориям на месяц |
| 7 | **Recurring** | Шаблоны регулярных операций |
| 8 | **Notifications** | Лог уведомлений |
| 9 | **Reports** | Графики и сводные отчёты |
| 10 | **Settings** | Настройки профиля и приложения |

---

## 🎨 Дизайн-система — Цветовая палитра

Стиль интерфейса: **Cutie / нежный девчачий** — мягкие розовые оттенки, скруглённые формы, пастельные акценты.

| # | Название | HEX | Роль в интерфейсе |
|---|---|---|---|
| 1 | Blush White | `#FFF0F5` | Основной фон всех экранов |
| 2 | Baby Pink | `#FFDCE8` | Фон карточек, теги, чипы категорий |
| 3 | Soft Rose | `#FFB3C6` | Шапка, навигационная панель, рамки |
| 4 | Pink Berry | `#E882B4` | CTA-кнопки, активные элементы, иконки |
| 5 | Deep Rose | `#C06090` | Заголовки, основной текст, акценты |

**Правила применения:**
- Фон страниц — `#FFF0F5`
- Фон карточек и блоков — `#FFDCE8` или белый `#FFFFFF`
- Основная кнопка (сохранить, добавить) — `#E882B4`, текст белый
- Заголовки окон и разделов — `#C06090`
- Прогресс-бар бюджета: зелёный до 80%, жёлтый 80–99%, красный при превышении

> Интерактивный предпросмотр палитры: [`palette_cutie.html`](./palette_cutie.html)

### Типографика

| Роль | Шрифт | Начертание | Размер |
|---|---|---|---|
| Заголовки (H1, H2) | **Comfortaa** | Bold | 22–28px |
| Подзаголовки (H3) | **Comfortaa** | Regular | 16–18px |
| Основной текст | **Nunito** | Regular | 14px |
| Числа / суммы | **Nunito** | SemiBold | 14–20px |
| Подписи, теги | **Nunito** | Light | 11–12px |

**Почему эти шрифты:**
- **Comfortaa** — округлые засечки, мягкие изгибы, отлично передаёт cutie-атмосферу в заголовках
- **Nunito** — слегка скруглённые буквы, очень читаем в мелком размере, гармонирует с Comfortaa

**Подключение в WPF** (шрифты подключаются как ресурс в проекте):
```
Resources/
└── Fonts/
    ├── Comfortaa-Bold.ttf
    ├── Comfortaa-Regular.ttf
    ├── Nunito-Regular.ttf
    ├── Nunito-SemiBold.ttf
    └── Nunito-Light.ttf
```

```xml
<!-- Colors.xaml — объявление шрифтов -->
<FontFamily x:Key="FontComfortaa">/Resources/Fonts/#Comfortaa</FontFamily>
<FontFamily x:Key="FontNunito">/Resources/Fonts/#Nunito</FontFamily>
```

> Скачать бесплатно (OFL-лицензия): [Comfortaa](https://fonts.google.com/specimen/Comfortaa) · [Nunito](https://fonts.google.com/specimen/Nunito)

---

## 📐 Нефункциональные требования

- Время отклика UI < 300 мс для стандартных операций
- Поддержка до 10 000 транзакций без деградации производительности
- Локальное хранение данных (PostgreSQL на машине пользователя)
- Пароли хранятся только в виде BCrypt-хэша, не в открытом виде
- Сессия пользователя сохраняется между перезапусками приложения
- Минимальные требования: Windows 10, 4 ГБ ОЗУ, 200 МБ дискового пространства

---

## 🗂️ Связанные файлы

- [`DATABASE.md`](./DATABASE.md) — полная схема базы данных, таблицы и связи
