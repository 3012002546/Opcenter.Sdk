namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// Indicates the mode in which the smoothing rules will be applied.
/// </summary>
public enum TagSmoothingMode
{
    /// <summary>
    /// The smoothing mode is based on Value. If the original value changes by more than the set absolute
    /// delta value, then the value is not smoothed but is saved as the original value.
    /// </summary>
    Value = 1,

    /// <summary>
    /// No smoothing mode will be applied.
    /// </summary>
    None = 0
}
