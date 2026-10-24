
namespace ZamzamUiCompact.Helpers;

public class TextToDecimalConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        decimal val = (decimal)value;
        return val.ToString() ?? "";

    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string val = (string)value;
        var result = decimal.Parse(val, CultureInfo.InvariantCulture);
        return result;

    }
}

