# -*- coding: utf-8 -*-
"""Generate missing UML diagrams for PinkCoin coursework via kroki.io"""
import base64, zlib, urllib.request, pathlib

OUT = pathlib.Path(__file__).parent

def render(code: str, engine: str, filename: str):
    compressed = zlib.compress(code.encode("utf-8"), 9)
    encoded = base64.urlsafe_b64encode(compressed).decode("ascii")
    url = f"https://kroki.io/{engine}/png/{encoded}"
    out = OUT / filename
    req = urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"})
    try:
        with urllib.request.urlopen(req, timeout=30) as resp:
            out.write_bytes(resp.read())
        print(f"  OK: {filename} ({out.stat().st_size} bytes)")
    except Exception as e:
        print(f"  FAIL: {filename} - {e}")

# ============================================================
# 1. IDEF0 Context (A-0)
# ============================================================
idef0_context = """@startuml
skinparam shadowing false
skinparam backgroundColor white
skinparam defaultTextAlignment center
skinparam rectangleBorderColor #333333
skinparam rectangleBackgroundColor #D6EAF8
skinparam arrowColor #333333
skinparam defaultFontName Arial

title IDEF0 \u2014 \u041a\u043e\u043d\u0442\u0435\u043a\u0441\u0442\u043d\u0430\u044f \u0434\u0438\u0430\u0433\u0440\u0430\u043c\u043c\u0430 (A-0)\\nPinkCoin: \u041a\u043e\u043d\u0442\u0440\u043e\u043b\u044c \u043f\u0435\u0440\u0441\u043e\u043d\u0430\u043b\u044c\u043d\u043e\u0433\u043e \u0431\u044e\u0434\u0436\u0435\u0442\u0430

rectangle "A0\\n\\n**\u0423\u043f\u0440\u0430\u0432\u043b\u0435\u043d\u0438\u0435 \u043f\u0435\u0440\u0441\u043e\u043d\u0430\u043b\u044c\u043d\u044b\u043c\\n\u0431\u044e\u0434\u0436\u0435\u0442\u043e\u043c**" as A0 #D6EAF8

rectangle "\u0414\u0430\u043d\u043d\u044b\u0435 \u043e\\n\u0434\u043e\u0445\u043e\u0434\u0430\u0445 \u0438 \u0440\u0430\u0441\u0445\u043e\u0434\u0430\u0445" as I1 #white
rectangle "\u041f\u0430\u0440\u0430\u043c\u0435\u0442\u0440\u044b\\n\u0441\u0447\u0435\u0442\u043e\u0432" as I2 #white
rectangle "\u0411\u044e\u0434\u0436\u0435\u0442\u043d\u044b\u0435\\n\u043b\u0438\u043c\u0438\u0442\u044b" as I3 #white

I1 -right-> A0
I2 -right-> A0
I3 -right-> A0

rectangle "\u0424\u0438\u043d\u0430\u043d\u0441\u043e\u0432\u044b\u0435\\n\u043e\u0442\u0447\u0451\u0442\u044b" as O1 #white
rectangle "\u0423\u0432\u0435\u0434\u043e\u043c\u043b\u0435\u043d\u0438\u044f\\n\u043e \u0431\u044e\u0434\u0436\u0435\u0442\u0435" as O2 #white
rectangle "\u042d\u043a\u0441\u043f\u043e\u0440\u0442\\n\u0434\u0430\u043d\u043d\u044b\u0445 (CSV)" as O3 #white

A0 -right-> O1
A0 -right-> O2
A0 -right-> O3

rectangle "\u0422\u0440\u0435\u0431\u043e\u0432\u0430\u043d\u0438\u044f\\n\u043f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044f" as C1 #white
rectangle "\u041f\u0440\u0430\u0432\u0438\u043b\u0430\\n\u0431\u044e\u0434\u0436\u0435\u0442\u0430" as C2 #white

C1 -down-> A0
C2 -down-> A0

rectangle "WPF .NET 8\\nC#" as M1 #white
rectangle "PostgreSQL 18" as M2 #white
rectangle "\u041f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044c" as M3 #white

M1 -up-> A0
M2 -up-> A0
M3 -up-> A0
@enduml"""

# ============================================================
# 2. IDEF0 Decomposition (A0)
# ============================================================
idef0_decomp = """@startuml
skinparam shadowing false
skinparam backgroundColor white
skinparam defaultTextAlignment center
skinparam rectangleBorderColor #333333
skinparam rectangleBackgroundColor #D6EAF8
skinparam arrowColor #333333
skinparam defaultFontName Arial

title IDEF0 \u2014 \u0414\u0435\u043a\u043e\u043c\u043f\u043e\u0437\u0438\u0446\u0438\u044f (A0)\\nPinkCoin: \u041a\u043e\u043d\u0442\u0440\u043e\u043b\u044c \u043f\u0435\u0440\u0441\u043e\u043d\u0430\u043b\u044c\u043d\u043e\u0433\u043e \u0431\u044e\u0434\u0436\u0435\u0442\u0430

rectangle "A1\\n\\n**\u0410\u0443\u0442\u0435\u043d\u0442\u0438\u0444\u0438\u043a\u0430\u0446\u0438\u044f\\n\u043f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044f**" as A1 #D6EAF8
rectangle "A2\\n\\n**\u0423\u043f\u0440\u0430\u0432\u043b\u0435\u043d\u0438\u0435\\n\u0441\u0447\u0435\u0442\u0430\u043c\u0438 \u0438 \u043e\u043f\u0435\u0440\u0430\u0446\u0438\u044f\u043c\u0438**" as A2 #D6EAF8
rectangle "A3\\n\\n**\u041a\u043e\u043d\u0442\u0440\u043e\u043b\u044c\\n\u0431\u044e\u0434\u0436\u0435\u0442\u0430**" as A3 #D6EAF8
rectangle "A4\\n\\n**\u0424\u043e\u0440\u043c\u0438\u0440\u043e\u0432\u0430\u043d\u0438\u0435\\n\u043e\u0442\u0447\u0451\u0442\u043e\u0432**" as A4 #D6EAF8

rectangle "\u041b\u043e\u0433\u0438\u043d / \u043f\u0430\u0440\u043e\u043b\u044c" as I1 #white
I1 -right-> A1

A1 -right-> A2 : \u0421\u0435\u0441\u0441\u0438\u044f\\n\u043f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044f

rectangle "\u0414\u0430\u043d\u043d\u044b\u0435\\n\u043e\u043f\u0435\u0440\u0430\u0446\u0438\u0439" as I2 #white
I2 -right-> A2

A2 -down-> A3 : \u0422\u0440\u0430\u043d\u0437\u0430\u043a\u0446\u0438\u0438\\n\u043f\u043e \u043a\u0430\u0442\u0435\u0433\u043e\u0440\u0438\u044f\u043c
A2 -right-> A4 : \u0418\u0441\u0442\u043e\u0440\u0438\u044f\\n\u043e\u043f\u0435\u0440\u0430\u0446\u0438\u0439

rectangle "\u041b\u0438\u043c\u0438\u0442\u044b\\n\u0431\u044e\u0434\u0436\u0435\u0442\u0430" as I3 #white
I3 -right-> A3

A3 -right-> A4 : \u0414\u0430\u043d\u043d\u044b\u0435\\n\u043e \u0431\u044e\u0434\u0436\u0435\u0442\u0430\u0445

rectangle "\u041e\u0442\u0447\u0451\u0442\u044b\\n\u0438 \u0433\u0440\u0430\u0444\u0438\u043a\u0438" as O1 #white
A4 -right-> O1

rectangle "\u0423\u0432\u0435\u0434\u043e\u043c\u043b\u0435\u043d\u0438\u044f" as O2 #white
A3 -down-> O2

rectangle "\u0422\u0440\u0435\u0431\u043e\u0432\u0430\u043d\u0438\u044f \u043f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044f" as C1 #white
C1 -down-> A1
C1 -down-> A2

rectangle "\u041f\u0440\u0430\u0432\u0438\u043b\u0430 \u0431\u044e\u0434\u0436\u0435\u0442\u0430" as C2 #white
C2 -down-> A3

rectangle "WPF .NET 8" as M1 #white
rectangle "PostgreSQL 18" as M2 #white
M1 -up-> A1
M1 -up-> A2
M2 -up-> A2
M2 -up-> A3
M2 -up-> A4
@enduml"""

# ============================================================
# 3. Component Diagram
# ============================================================
component = """@startuml
skinparam shadowing false
skinparam backgroundColor white
skinparam componentStyle rectangle
skinparam defaultFontName Arial

title \u0414\u0438\u0430\u0433\u0440\u0430\u043c\u043c\u0430 \u043a\u043e\u043c\u043f\u043e\u043d\u0435\u043d\u0442\u043e\u0432 PinkCoin

package "\u0421\u043b\u043e\u0439 \u043f\u0440\u0435\u0434\u0441\u0442\u0430\u0432\u043b\u0435\u043d\u0438\u044f (Views)" {
    [LoginWindow] as LW
    [RegisterWindow] as RW
    [MainWindow] as MW
    [DashboardPage] as DP
    [AccountsPage] as AP
    [TransactionsPage] as TP
    [ReportsPage] as RP
    [SettingsPage] as SP
    [BudgetPage] as BP
}

package "\u0421\u043b\u043e\u0439 \u043b\u043e\u0433\u0438\u043a\u0438 (ViewModels)" {
    [LoginViewModel] as LVM
    [MainViewModel] as MVM
    [DashboardViewModel] as DVM
    [AccountsViewModel] as AVM
    [TransactionsViewModel] as TVM
    [ReportsViewModel] as RVM
    [BudgetViewModel] as BVM
}

package "\u0421\u043b\u043e\u0439 \u0441\u0435\u0440\u0432\u0438\u0441\u043e\u0432 (Services)" {
    [AuthService] as AS
    [AccountService] as ACS
    [TransactionService] as TS
    [BudgetService] as BS
    [ReportService] as RS
    [NotificationService] as NS
    [LocalizationManager] as LM
}

package "\u0421\u043b\u043e\u0439 \u0434\u0430\u043d\u043d\u044b\u0445 (Data)" {
    [AppDbContext] as DB
    [Entity Framework Core] as EF
}

database "PostgreSQL 18\\nbudget_db" as PG

LW --> LVM
MW --> MVM
DP --> DVM
AP --> AVM
TP --> TVM
RP --> RVM
BP --> BVM

LVM --> AS
DVM --> TS
DVM --> BS
AVM --> ACS
TVM --> TS
RVM --> RS
BVM --> BS

AS --> DB
ACS --> DB
TS --> DB
BS --> DB
RS --> DB
NS --> DB

DB --> EF
EF --> PG
@enduml"""

# ============================================================
# 4. Sequence #2 - Add Transaction
# ============================================================
sequence_transaction = """@startuml
skinparam shadowing false
skinparam backgroundColor white
skinparam sequenceMessageAlign center
skinparam defaultFontName Arial

title \u0414\u0438\u0430\u0433\u0440\u0430\u043c\u043c\u0430 \u043f\u043e\u0441\u043b\u0435\u0434\u043e\u0432\u0430\u0442\u0435\u043b\u044c\u043d\u043e\u0441\u0442\u0438: \u0414\u043e\u0431\u0430\u0432\u043b\u0435\u043d\u0438\u0435 \u0442\u0440\u0430\u043d\u0437\u0430\u043a\u0446\u0438\u0438

actor "\u041f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044c" as U
participant "TransactionsPage" as V
participant "TransactionsViewModel" as VM
participant "TransactionService" as S
database "PostgreSQL\\nbudget_db" as DB

U -> V : \u041d\u0430\u0436\u0430\u0442\u044c \u00ab+ \u0414\u043e\u0431\u0430\u0432\u0438\u0442\u044c \u043e\u043f\u0435\u0440\u0430\u0446\u0438\u044e\u00bb
activate V
V -> V : \u041e\u0442\u043a\u0440\u044b\u0442\u044c AddTransactionDialog
V -> U : \u041f\u043e\u043a\u0430\u0437\u0430\u0442\u044c \u0444\u043e\u0440\u043c\u0443
deactivate V

U -> V : \u0417\u0430\u043f\u043e\u043b\u043d\u0438\u0442\u044c \u043f\u043e\u043b\u044f\\n(\u0441\u0443\u043c\u043c\u0430, \u043a\u0430\u0442\u0435\u0433\u043e\u0440\u0438\u044f, \u0441\u0447\u0451\u0442, \u0434\u0430\u0442\u0430)
activate V
V -> VM : AddTransactionCommand
activate VM

VM -> VM : \u0412\u0430\u043b\u0438\u0434\u0430\u0446\u0438\u044f \u0434\u0430\u043d\u043d\u044b\u0445
alt \u0412\u0430\u043b\u0438\u0434\u0430\u0446\u0438\u044f \u043d\u0435 \u043f\u0440\u043e\u0439\u0434\u0435\u043d\u0430
    VM --> V : \u0421\u043e\u043e\u0431\u0449\u0435\u043d\u0438\u0435 \u043e\u0431 \u043e\u0448\u0438\u0431\u043a\u0435
    V --> U : \u041f\u043e\u043a\u0430\u0437\u0430\u0442\u044c \u043e\u0448\u0438\u0431\u043a\u0443
else \u0412\u0430\u043b\u0438\u0434\u0430\u0446\u0438\u044f \u043f\u0440\u043e\u0439\u0434\u0435\u043d\u0430
    VM -> S : AddAsync(transaction)
    activate S
    S -> DB : INSERT INTO transactions
    activate DB
    DB -> DB : trg_update_balance\\n(\u043e\u0431\u043d\u043e\u0432\u0438\u0442\u044c \u0431\u0430\u043b\u0430\u043d\u0441)
    DB -> DB : trg_check_budget\\n(\u043f\u0440\u043e\u0432\u0435\u0440\u0438\u0442\u044c \u043b\u0438\u043c\u0438\u0442)
    DB --> S : OK
    deactivate DB
    S --> VM : \u0422\u0440\u0430\u043d\u0437\u0430\u043a\u0446\u0438\u044f \u0441\u043e\u0437\u0434\u0430\u043d\u0430
    deactivate S
    VM -> VM : \u041e\u0431\u043d\u043e\u0432\u0438\u0442\u044c \u0441\u043f\u0438\u0441\u043e\u043a
    VM --> V : \u0417\u0430\u043a\u0440\u044b\u0442\u044c \u0434\u0438\u0430\u043b\u043e\u0433
    V --> U : \u041e\u0431\u043d\u043e\u0432\u043b\u0451\u043d\u043d\u044b\u0439 \u0441\u043f\u0438\u0441\u043e\u043a
end
deactivate VM
deactivate V
@enduml"""

# ============================================================
# 5. Sequence #3 - Budget Control
# ============================================================
sequence_budget = """@startuml
skinparam shadowing false
skinparam backgroundColor white
skinparam sequenceMessageAlign center
skinparam defaultFontName Arial

title \u0414\u0438\u0430\u0433\u0440\u0430\u043c\u043c\u0430 \u043f\u043e\u0441\u043b\u0435\u0434\u043e\u0432\u0430\u0442\u0435\u043b\u044c\u043d\u043e\u0441\u0442\u0438: \u041a\u043e\u043d\u0442\u0440\u043e\u043b\u044c \u0431\u044e\u0434\u0436\u0435\u0442\u0430

actor "\u041f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u0442\u0435\u043b\u044c" as U
participant "BudgetPage" as V
participant "BudgetViewModel" as VM
participant "BudgetService" as BS
participant "NotificationService" as NS
database "PostgreSQL\\nbudget_db" as DB

U -> V : \u041e\u0442\u043a\u0440\u044b\u0442\u044c \u00ab\u0411\u044e\u0434\u0436\u0435\u0442\u00bb
activate V
V -> VM : LoadBudgets()
activate VM
VM -> BS : GetBudgetsAsync(userId)
activate BS
BS -> DB : SELECT FROM v_budget_progress
activate DB
DB --> BS : \u0421\u043f\u0438\u0441\u043e\u043a \u0431\u044e\u0434\u0436\u0435\u0442\u043e\u0432
deactivate DB
BS --> VM : List<BudgetProgress>
deactivate BS
VM --> V : \u041e\u0442\u043e\u0431\u0440\u0430\u0437\u0438\u0442\u044c \u043f\u0440\u043e\u0433\u0440\u0435\u0441\u0441
V --> U : \u041a\u0430\u0442\u0435\u0433\u043e\u0440\u0438\u0438 \u0441 % \u0438\u0441\u043f\u043e\u043b\u044c\u0437\u043e\u0432\u0430\u043d\u0438\u044f
deactivate VM
deactivate V

== \u0414\u043e\u0431\u0430\u0432\u043b\u0435\u043d\u0438\u0435 \u043b\u0438\u043c\u0438\u0442\u0430 ==

U -> V : \u041d\u0430\u0436\u0430\u0442\u044c \u00ab+ \u0414\u043e\u0431\u0430\u0432\u0438\u0442\u044c \u043b\u0438\u043c\u0438\u0442\u00bb
activate V
V -> V : \u041e\u0442\u043a\u0440\u044b\u0442\u044c SetBudgetDialog
V -> U : \u0424\u043e\u0440\u043c\u0430 (\u043a\u0430\u0442\u0435\u0433\u043e\u0440\u0438\u044f, \u0441\u0443\u043c\u043c\u0430)
U -> V : \u0417\u0430\u043f\u043e\u043b\u043d\u0438\u0442\u044c \u0438 \u0441\u043e\u0445\u0440\u0430\u043d\u0438\u0442\u044c
V -> VM : SetBudgetCommand
activate VM
VM -> BS : SetBudgetAsync(budget)
activate BS
BS -> DB : INSERT INTO budgets
activate DB
DB --> BS : OK
deactivate DB
BS --> VM : \u0411\u044e\u0434\u0436\u0435\u0442 \u0441\u043e\u0445\u0440\u0430\u043d\u0451\u043d
deactivate BS
VM --> V : \u041e\u0431\u043d\u043e\u0432\u0438\u0442\u044c \u0441\u043f\u0438\u0441\u043e\u043a
V --> U : \u041e\u0431\u043d\u043e\u0432\u043b\u0451\u043d\u043d\u044b\u0439 \u0431\u044e\u0434\u0436\u0435\u0442
deactivate VM
deactivate V
@enduml"""

# ============================================================
print("Generating diagrams with Cyrillic...")
render(idef0_context, "plantuml", "idef0_context.png")
render(idef0_decomp, "plantuml", "idef0_decomp.png")
render(component, "plantuml", "component.png")
render(sequence_transaction, "plantuml", "sequence_transaction.png")
render(sequence_budget, "plantuml", "sequence_budget.png")
print("Done")
