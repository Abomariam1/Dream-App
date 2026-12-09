using ZamzamUiCompact.Models.InterFaces;

namespace ZamzamUiCompact.Models.Common;

public class Model : IModel
{
    public Guid? Id { get; set; } = Guid.Empty;

    public override bool Equals(object? obj)
    {
        return obj is Model model &&
               Id.Equals(model.Id);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }

    public static bool operator ==(Model? left, Model? right)
    {
        return EqualityComparer<Model>.Default.Equals(left, right);
    }

    public static bool operator !=(Model? left, Model? right)
    {
        return !(left == right);
    }
}


