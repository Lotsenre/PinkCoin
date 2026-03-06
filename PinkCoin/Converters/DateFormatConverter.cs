using System.Globalization;
using System.Windows.Data;

namespace PinkCoin.Converters;

public class DateFormatConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string format = parameter as string ?? "dd.MM.yy";
        return value switch
        {
            DateOnly d => d.ToString(format),
            DateTime dt => dt.ToString(format),
            _ => value?.ToString() ?? ""
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
