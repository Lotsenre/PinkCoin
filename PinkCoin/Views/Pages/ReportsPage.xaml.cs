using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using PinkCoin.Services.Interfaces;
using SkiaSharp;

namespace PinkCoin.Views.Pages;

public partial class ReportsPage : Page
{
    private static readonly string[] MonthNames =
        { "", "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
          "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

    public ReportsPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;
        var userId = App.CurrentUser.Id;
        var year = DateTime.Now.Year;

        PeriodText.Text = year.ToString();

        using var scope = App.Services.CreateScope();
        var reportService = scope.ServiceProvider.GetRequiredService<IReportService>();

        // Monthly report
        var monthly = await reportService.GetMonthlyReportAsync(userId, year);
        var activeMonths = monthly.Where(m => m.Income > 0 || m.Expense > 0).ToList();

        // Bar chart
        var barChart = new LiveChartsCore.SkiaSharpView.WPF.CartesianChart
        {
            Series = new ISeries[]
            {
                new ColumnSeries<decimal>
                {
                    Values = monthly.Select(m => m.Income).ToArray(),
                    Name = "Доходы",
                    Fill = new SolidColorPaint(SKColor.Parse("#4CAF50")),
                    MaxBarWidth = 20
                },
                new ColumnSeries<decimal>
                {
                    Values = monthly.Select(m => m.Expense).ToArray(),
                    Name = "Расходы",
                    Fill = new SolidColorPaint(SKColor.Parse("#E882B4")),
                    MaxBarWidth = 20
                }
            },
            XAxes = new[] { new Axis { Labels = monthly.Select(m => MonthNames[m.Month][..3]).ToArray() } },
            Height = 260
        };
        BarChartHost.Content = barChart;

        // Pie chart — category breakdown for current year
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);
        var breakdown = await reportService.GetCategoryBreakdownAsync(userId, from, to);

        var pieColors = new[] { "#E882B4", "#FFB3C6", "#FFA0A0", "#C9A0C0", "#FFDCE8", "#C06090" };
        var pieSeries = new List<ISeries>();
        var legendItems = new List<ReportLegendItem>();
        int i = 0;

        foreach (var kvp in breakdown.OrderByDescending(x => x.Value))
        {
            var color = SKColor.Parse(pieColors[i % pieColors.Length]);
            pieSeries.Add(new PieSeries<decimal>
            {
                Values = new[] { kvp.Value },
                Name = kvp.Key,
                Fill = new SolidColorPaint(color),
                MaxRadialColumnWidth = 60
            });
            legendItems.Add(new ReportLegendItem
            {
                Name = kvp.Key,
                ValueStr = $"{Services.LocalizationManager.CurrencySymbol} {kvp.Value:N0}",
                Color = new SolidColorBrush(Color.FromRgb(color.Red, color.Green, color.Blue))
            });
            i++;
        }

        var pieChart = new LiveChartsCore.SkiaSharpView.WPF.PieChart
        {
            Series = pieSeries,
            Width = 140,
            Height = 140
        };
        PieChartHost.Content = pieChart;
        PieLegend.ItemsSource = legendItems;

        // Compare chart — last 2 months savings
        if (activeMonths.Count >= 2)
        {
            var last2 = activeMonths.TakeLast(2).ToList();
            var compareChart = new LiveChartsCore.SkiaSharpView.WPF.CartesianChart
            {
                Series = new ISeries[]
                {
                    new ColumnSeries<decimal>
                    {
                        Values = last2.Select(m => m.Balance).ToArray(),
                        Name = "Баланс",
                        Fill = new SolidColorPaint(SKColor.Parse("#E882B4")),
                        MaxBarWidth = 40
                    }
                },
                XAxes = new[] { new Axis { Labels = last2.Select(m => MonthNames[m.Month]).ToArray() } },
                Height = 260
            };
            CompareChartHost.Content = compareChart;
        }

        // Summary table
        var tableItems = activeMonths.Select((m, idx) => new ReportTableItem
        {
            MonthName = MonthNames[m.Month],
            IncomeStr = $"+{m.Income:N0} {Services.LocalizationManager.CurrencySymbol}",
            ExpenseStr = $"−{m.Expense:N0} {Services.LocalizationManager.CurrencySymbol}",
            BalanceStr = $"{(m.Balance >= 0 ? "+" : "")}{m.Balance:N0} {Services.LocalizationManager.CurrencySymbol}",
            RowBg = idx % 2 == 1
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8FC")!)
                : Brushes.White
        }).ToList();

        SummaryTable.ItemsSource = tableItems;
    }

    private async void ExportCsv_Click(object sender, RoutedEventArgs e)
    {
        if (App.CurrentUser == null) return;

        var year = DateTime.Now.Year;
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);

        using var scope = App.Services.CreateScope();
        var reportService = scope.ServiceProvider.GetRequiredService<IReportService>();
        var csvData = await reportService.ExportToCsvAsync(App.CurrentUser.Id, from, to);

        var dialog = new SaveFileDialog
        {
            FileName = $"PinkCoin_Report_{year}.csv",
            Filter = "CSV файлы (*.csv)|*.csv",
            DefaultExt = ".csv"
        };

        if (dialog.ShowDialog() == true)
        {
            await File.WriteAllBytesAsync(dialog.FileName, csvData);
            MessageBox.Show("Отчёт экспортирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

public class ReportLegendItem
{
    public string Name { get; set; } = "";
    public string ValueStr { get; set; } = "";
    public Brush Color { get; set; } = Brushes.Pink;
}

public class ReportTableItem
{
    public string MonthName { get; set; } = "";
    public string IncomeStr { get; set; } = "";
    public string ExpenseStr { get; set; } = "";
    public string BalanceStr { get; set; } = "";
    public Brush RowBg { get; set; } = Brushes.White;
}
