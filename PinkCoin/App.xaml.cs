using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services;
using PinkCoin.Services.Interfaces;
using PinkCoin.ViewModels;
using PinkCoin.ViewModels.Auth;
using PinkCoin.Views.Auth;

namespace PinkCoin;

public partial class App : Application
{
    private ServiceProvider _serviceProvider = null!;

    public static User? CurrentUser { get; set; }
    public static ServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<IRecurringService, RecurringService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IReportService, ReportService>();

        // ViewModels
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<AccountsViewModel>();
        services.AddTransient<TransactionsViewModel>();
        services.AddTransient<TransfersViewModel>();
        services.AddTransient<CategoriesViewModel>();
        services.AddTransient<BudgetViewModel>();
        services.AddTransient<RecurringViewModel>();
        services.AddTransient<NotificationsViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<SettingsViewModel>();

        _serviceProvider = services.BuildServiceProvider();
        Services = _serviceProvider;

        // Ensure DB exists
        using (var scope = _serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            // Ensure preferred_currency column exists (EnsureCreated doesn't update existing schema)
            try
            {
                db.Database.ExecuteSqlRaw(
                    "ALTER TABLE users ADD COLUMN IF NOT EXISTS preferred_currency VARCHAR(10) DEFAULT 'RUB'");
            }
            catch { /* column already exists */ }
        }

        // Show login window
        var loginWindow = new LoginWindow();
        loginWindow.DataContext = _serviceProvider.GetRequiredService<LoginViewModel>();
        loginWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider.Dispose();
        base.OnExit(e);
    }
}
