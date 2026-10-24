namespace Zamzam.Domain.V2.Types;
/// <summary>
/// Specifies the available filter types for a water filtration system.
/// </summary>
/// <remarks>Use this enumeration to indicate the configuration of filter stages in supported filtration devices.
/// The values correspond to common filter arrangements and may affect system compatibility or performance.</remarks>
public enum FilterType
{
    None,
    FiveSatges,
    SevenStages
}

