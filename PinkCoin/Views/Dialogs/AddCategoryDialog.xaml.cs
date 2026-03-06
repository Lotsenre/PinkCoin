using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Dialogs;

public partial class AddCategoryDialog : Window
{
    public AddCategoryDialog()
    {
        InitializeComponent();
    }

    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Введите название категории", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var type = (TypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "expense";
        var icon = string.IsNullOrWhiteSpace(IconBox.Text) ? "📦" : IconBox.Text.Trim();
        var color = string.IsNullOrWhiteSpace(ColorBox.Text) ? "#FFDCE8" : ColorBox.Text.Trim();

        using var scope = App.Services.CreateScope();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();

        await categoryService.CreateCategoryAsync(new Category
        {
            UserId = App.CurrentUser!.Id,
            Name = name,
            Type = type,
            Icon = icon,
            Color = color
        });

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
