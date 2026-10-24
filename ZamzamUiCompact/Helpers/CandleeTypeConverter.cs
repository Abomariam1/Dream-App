namespace ZamzamUiCompact.Helpers;
public class CandleeTypeConverter: IValueConverter
{
    private string[] typeArray =
    ["مرحلة اولى",
                "مرحلة ثانية",
                "مرحلة ثالثة",
                "مرحلة رابعة",
                "مرحلة خامسة",
                "مرحلة سادسة",
                "مرحلة سابعة",
               ];

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return typeArray[(byte)value];
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Array.FindIndex(typeArray, (arr) => arr == (string)value);
    }
}

