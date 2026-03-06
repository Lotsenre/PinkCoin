using Microsoft.EntityFrameworkCore;
using PinkCoin.Models;

namespace PinkCoin.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Transfer> Transfers { get; set; }
    public DbSet<RecurringTransaction> RecurringTransactions { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Budget: unique constraint per user/category/month/year
        modelBuilder.Entity<Budget>()
            .HasIndex(b => new { b.UserId, b.CategoryId, b.Month, b.Year })
            .IsUnique();

        // Precision for money fields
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

        modelBuilder.Entity<RecurringTransaction>()
            .Property(r => r.Amount)
            .HasPrecision(15, 2);

        // Transfer: two FKs to accounts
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

        // Table names to match existing DB
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<Account>().ToTable("accounts");
        modelBuilder.Entity<Category>().ToTable("categories");
        modelBuilder.Entity<Transaction>().ToTable("transactions");
        modelBuilder.Entity<Budget>().ToTable("budgets");
        modelBuilder.Entity<Transfer>().ToTable("transfers");
        modelBuilder.Entity<RecurringTransaction>().ToTable("recurring_transactions");
        modelBuilder.Entity<Notification>().ToTable("notifications");

        // Column name mappings (snake_case)
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.Id).HasColumnName("id");
            e.Property(u => u.Username).HasColumnName("username");
            e.Property(u => u.Email).HasColumnName("email");
            e.Property(u => u.PasswordHash).HasColumnName("password_hash");
            e.Property(u => u.CreatedAt).HasColumnName("created_at");
            e.Property(u => u.UpdatedAt).HasColumnName("updated_at");
            e.Property(u => u.PreferredCurrency).HasColumnName("preferred_currency").HasDefaultValue("RUB");
        });

        modelBuilder.Entity<Account>(e =>
        {
            e.Property(a => a.Id).HasColumnName("id");
            e.Property(a => a.UserId).HasColumnName("user_id");
            e.Property(a => a.Name).HasColumnName("name");
            e.Property(a => a.Balance).HasColumnName("balance");
            e.Property(a => a.Currency).HasColumnName("currency");
            e.Property(a => a.Type).HasColumnName("type");
            e.Property(a => a.IsActive).HasColumnName("is_active");
            e.Property(a => a.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Id).HasColumnName("id");
            e.Property(c => c.UserId).HasColumnName("user_id");
            e.Property(c => c.Name).HasColumnName("name");
            e.Property(c => c.Type).HasColumnName("type");
            e.Property(c => c.Color).HasColumnName("color");
            e.Property(c => c.Icon).HasColumnName("icon");
            e.Property(c => c.IsActive).HasColumnName("is_active");
            e.Property(c => c.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Transaction>(e =>
        {
            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.AccountId).HasColumnName("account_id");
            e.Property(t => t.CategoryId).HasColumnName("category_id");
            e.Property(t => t.Type).HasColumnName("type");
            e.Property(t => t.Amount).HasColumnName("amount");
            e.Property(t => t.Description).HasColumnName("description");
            e.Property(t => t.TransactionDate).HasColumnName("transaction_date");
            e.Property(t => t.CreatedAt).HasColumnName("created_at");
            e.Property(t => t.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Budget>(e =>
        {
            e.Property(b => b.Id).HasColumnName("id");
            e.Property(b => b.UserId).HasColumnName("user_id");
            e.Property(b => b.CategoryId).HasColumnName("category_id");
            e.Property(b => b.LimitAmount).HasColumnName("limit_amount");
            e.Property(b => b.Month).HasColumnName("month");
            e.Property(b => b.Year).HasColumnName("year");
            e.Property(b => b.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Transfer>(e =>
        {
            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.UserId).HasColumnName("user_id");
            e.Property(t => t.FromAccountId).HasColumnName("from_account_id");
            e.Property(t => t.ToAccountId).HasColumnName("to_account_id");
            e.Property(t => t.Amount).HasColumnName("amount");
            e.Property(t => t.Description).HasColumnName("description");
            e.Property(t => t.TransferDate).HasColumnName("transfer_date");
            e.Property(t => t.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<RecurringTransaction>(e =>
        {
            e.Property(r => r.Id).HasColumnName("id");
            e.Property(r => r.UserId).HasColumnName("user_id");
            e.Property(r => r.AccountId).HasColumnName("account_id");
            e.Property(r => r.CategoryId).HasColumnName("category_id");
            e.Property(r => r.Type).HasColumnName("type");
            e.Property(r => r.Amount).HasColumnName("amount");
            e.Property(r => r.Description).HasColumnName("description");
            e.Property(r => r.Frequency).HasColumnName("frequency");
            e.Property(r => r.DayOfMonth).HasColumnName("day_of_month");
            e.Property(r => r.NextDate).HasColumnName("next_date");
            e.Property(r => r.IsActive).HasColumnName("is_active");
            e.Property(r => r.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.Property(n => n.Id).HasColumnName("id");
            e.Property(n => n.UserId).HasColumnName("user_id");
            e.Property(n => n.BudgetId).HasColumnName("budget_id");
            e.Property(n => n.Type).HasColumnName("type");
            e.Property(n => n.Message).HasColumnName("message");
            e.Property(n => n.IsRead).HasColumnName("is_read");
            e.Property(n => n.CreatedAt).HasColumnName("created_at");
        });
    }
}
