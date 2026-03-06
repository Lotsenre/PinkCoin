using System.Globalization;
using System.Windows.Data;

namespace PinkCoin.Converters;

public class PercentageConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length >= 2
            && values[0] is decimal spent
            && values[1] is decimal limit
            && limit > 0)
        {
            return Math.Min(100, (double)(spent / limit * 100));
        }
        return 0.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
