using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Weiqi.Core;

namespace Weiqi.WPF.Converters;

public class StoneColorToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is StoneColor color)
        {
            return color switch
            {
                StoneColor.Black => Brushes.Black,
                StoneColor.White => Brushes.White,
                _ => Brushes.Transparent
            };
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class StoneColorToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is StoneColor color)
        {
            return color switch
            {
                StoneColor.Black => "黑方",
                StoneColor.White => "白方",
                _ => "无"
            };
        }
        return "无";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
