namespace ZamzamUiCompact.Helpers;

public class BytesToImageConverter: MarkupExtension, IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        BitmapImage? image = new(new Uri("pack://application:,,,/Assets/zamzamlogo.png"));
        if(value is byte[] bytes && bytes != null && bytes.Length > 0 && bytes[0] > 0)
        {
            MemoryStream memory = new(bytes!);
            try
            {
                image.BeginInit();
                image.StreamSource = memory;
                image.EndInit();
            }
            catch(Exception)
            {
                image = new BitmapImage(new Uri("pack://application:,,,/Assets/zamzamlogo.png"));
            }
        }
        return image;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        BitmapImage? imageSource = (BitmapImage)value;
        imageSource ??= new BitmapImage(new Uri("pack://application:,,,/Assets/zamzamlogo.png"));
        Stream stream = imageSource.StreamSource;
        byte[] buffer = [];
        using(BinaryReader br = new(stream))
            buffer = br.ReadBytes((int)stream.Length);
        return buffer;
    }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return new BytesToImageConverter();
    }
}
