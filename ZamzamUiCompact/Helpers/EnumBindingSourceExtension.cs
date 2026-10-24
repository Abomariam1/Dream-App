
namespace ZamzamUiCompact.Helpers;
public class EnumBindingSourceExtension: MarkupExtension
{
    public Type EnumType { get; private set; }

    public EnumBindingSourceExtension(Type enumType)
    {
        if(enumType == null || !enumType.IsEnum)
            throw new Exception("EnumType must not be null and of type enum");
        EnumType = enumType;
    }
    public override object ProvideValue(IServiceProvider serviceProvider) => Enum.GetValues(EnumType);
}

