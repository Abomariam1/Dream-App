namespace Zamzam.Domain.V2.Types;

/// <summary>
/// Specifies the available stages of a candle, typically used to represent sequential phases or levels in a process.
/// </summary>
/// <remarks>Use this enumeration to indicate or track the current stage of a candle in scenarios where multiple,
/// ordered stages are relevant. The stages are named sequentially from first to seventh, allowing for clear and
/// type-safe representation of progression.</remarks>
public enum CandleType : byte
{
    FirstStage,
    SecondStage,
    ThirdStage,
    FourthStage,
    FifthStage,
    SixthStage,
    SeventhStage,

}

