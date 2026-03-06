using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;
using PinkCoin.Services;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Pages;

public partial class TransactionsPage : Page
{
    private int _currentPage = 1;
    private const int PageSize = 10;
    private int _totalCount;
    private string? _filterType;
    private int? _filterCategoryId;
    private string? _searchText;

    public TransactionsPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();

        var now = DateTime.Now;
        var monthNames = new[] { "", "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
        DateChipText.Text = $"{monthNames[now.Month]} {now.Year}";
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;
        var userId = App.CurrentUser.Id;

        using var scope = App.Services.CreateScope();
        var txService = scope.ServiceProvider.GetRequiredService<ITransactionService>();

        var now = DateTime.Now;
        var from = new DateOnly(now.Year, now.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);

        _totalCount = await txService.GetTransactionCountAsync(userId, from, to,
            _filterType, _filterCategoryId, search: _searchText);

        var transactions = await txService.GetTransactionsAsync(userId, from, to,
            _filterType, _filterCategoryId, search: _searchText,
            page: _currentPage, pageSize: PageSize);

        var items = transactions.Select((t, idx) => new TxTableItem
        {
            Id = t.Id,
            DateStr = t.TransactionDate.ToString("dd.MM.yy"),
            Description = t.Description ?? "—",
            CategoryName = t.Category?.Name ?? "—",
            AccountName = t.Account?.Name ?? "—",
            AmountStr = t.Type == "income"
                ? $"+ {t.Amount:N0} {Services.LocalizationManager.CurrencySymbol}"
                : $"- {t.Amount:N0} {Services.LocalizationManager.CurrencySymbol}",
            AmountColor = t.Type == "income"
                ? new SolidColorBrush(Color.FromRgb(76, 175, 80))
                : new SolidColorBrush(Color.FromRgb(229, 115, 115)),
            RowBg = idx % 2 == 1
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8FB")!)
                : Brushes.Transparent
        }).ToList();

        TxList.ItemsSource = items;

        var totalPages = Math.Max(1, (int)Math.Ceiling((double)_totalCount / PageSize));
        PageInfo.Text = $"Стр. {_currentPage} из {totalPages}";
        PrevBtn.IsEnabled = _currentPage > 1;
        NextBtn.IsEnabled = _currentPage < totalPages;
    }

    private async void AddTransaction_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddTransactionDialog { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
        {
            _currentPage = 1;
            await LoadDataAsync();
        }
    }

    private async void Edit_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is TextBlock tb && tb.Tag is int txId)
        {
            using var scope = App.Services.CreateScope();
            var txService = scope.ServiceProvider.GetRequiredService<ITransactionService>();

            var txList = await txService.GetTransactionsAsync(App.CurrentUser!.Id);
            var tx = txList.FirstOrDefault(t => t.Id == txId);
            if (tx == null) return;

            var dialog = new AddTransactionDialog(tx) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true)
                await LoadDataAsync();
        }
    }

    private async void Delete_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is TextBlock tb && tb.Tag is int txId)
        {
            var result = MessageBox.Show("Удалить эту операцию?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var scope = App.Services.CreateScope();
            var txService = scope.ServiceProvider.GetRequiredService<ITransactionService>();
            await txService.DeleteTransactionAsync(txId);
            await LoadDataAsync();
        }
    }

    private void TypeFilter_Click(object sender, MouseButtonEventArgs e)
    {
        if (_filterType == null)
        {
            _filterType = "expense";
            TypeChipText.Text = "Тип: Расход";
        }
        else if (_filterType == "expense")
        {
            _filterType = "income";
            TypeChipText.Text = "Тип: Доход";
        }
        else
        {
            _filterType = null;
            TypeChipText.Text = "Тип: Все";
        }
        _currentPage = 1;
        _ = LoadDataAsync();
    }

    private async void CategoryFilter_Click(object sender, MouseButtonEventArgs e)
    {
        using var scope = App.Services.CreateScope();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
        var categories = await categoryService.GetCategoriesAsync(App.CurrentUser!.Id);

        var menu = new System.Windows.Controls.ContextMenu();

        var allItem = new System.Windows.Controls.MenuItem
        {
            Header = Services.LocalizationManager.Get("Tx_TypeAll").Replace("Тип: ", "").Replace("Type: ", ""),
            Tag = (int?)null
        };
        allItem.Click += (s1, e1) =>
        {
            _filterCategoryId = null;
            CategoryChipText.Text = Services.LocalizationManager.Get("Tx_Category");
            _currentPage = 1;
            _ = LoadDataAsync();
        };
        menu.Items.Add(allItem);

        foreach (var cat in categories)
        {
            var item = new System.Windows.Controls.MenuItem
            {
                Header = $"{cat.Icon} {cat.Name}",
                Tag = cat.Id
            };
            item.Click += (s2, e2) =>
            {
                _filterCategoryId = cat.Id;
                CategoryChipText.Text = cat.Name;
                _currentPage = 1;
                _ = LoadDataAsync();
            };
            menu.Items.Add(item);
        }

        menu.IsOpen = true;
    }

    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        _searchText = string.IsNullOrWhiteSpace(SearchBox.Text) ? null : SearchBox.Text.Trim();
        _currentPage = 1;
        _ = LoadDataAsync();
    }

    private async void Prev_Click(object sender, RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            await LoadDataAsync();
        }
    }

    private async void Next_Click(object sender, RoutedEventArgs e)
    {
        var totalPages = Math.Max(1, (int)Math.Ceiling((double)_totalCount / PageSize));
        if (_currentPage < totalPages)
        {
            _currentPage++;
            await LoadDataAsync();
        }
    }
}

public class TxTableItem
{
    public int Id { get; set; }
    public string DateStr { get; set; } = "";
    public string Description { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public string AccountName { get; set; } = "";
    public string AmountStr { get; set; } = "";
    public Brush AmountColor { get; set; } = Brushes.Black;
    public Brush RowBg { get; set; } = Brushes.Transparent;
}
