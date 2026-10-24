namespace ZamzamUiCompact.Helpers
{
    internal class EnumToBooleanConverter: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(parameter is not String enumString)
            {
                throw new ArgumentException("Exception EnumToBooleanConverter Parameter Must Be An Enum Name");
            }

            if(!Enum.IsDefined(typeof(SystemTheme), value))
            {
                throw new ArgumentException("Exception EnumToBooleanConverter Parameter Must Be An Enum Name");
            }

            var enumValue = Enum.Parse(typeof(SystemTheme), enumString);

            return enumValue.Equals(value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(parameter is not String enumString)
            {
                throw new ArgumentException("Exception EnumToBooleanConverter Parameter Must Be An Enum Name");
            }

            return Enum.Parse(typeof(ApplicationTheme), enumString);
        }
    }
}
