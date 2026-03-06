using System.Globalization;
using System.Windows.Data;

namespace PinkCoin.Converters;

public class TransactionTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string type)
        {
            return type switch
            {
                "income" => "+ ",
                "expense" => "- ",
                _ => ""
            };
        }
        return "";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
