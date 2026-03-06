using System.Windows;

namespace PinkCoin.Services;

public static class LocalizationManager
{
    private static string _currentLang = "ru";

    public static string CurrentLanguage => _currentLang;

    public static void SetLanguage(string lang)
    {
        _currentLang = lang;

        var dict = new ResourceDictionary
        {
            Source = new Uri($"Resources/Lang/{lang}.xaml", UriKind.Relative)
        };

        // Remove old lang dictionary and add new one
        var app = Application.Current;
        var toRemove = app.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source?.OriginalString.Contains("Resources/Lang/") == true);

        if (toRemove != null)
            app.Resources.MergedDictionaries.Remove(toRemove);

        app.Resources.MergedDictionaries.Add(dict);
    }

    public static string Get(string key)
    {
        return Application.Current.TryFindResource(key) as string ?? key;
    }

    public static string CurrencySymbol
    {
        get
        {
            var code = App.CurrentUser?.PreferredCurrency ?? "RUB";
            return code switch
            {
                "USD" => "$",
                "EUR" => "€",
                _ => "₽"
            };
        }
    }

    public static string FormatAmount(decimal amount, string? format = "N2")
    {
        return $"{CurrencySymbol} {amount.ToString(format)}";
    }
}
