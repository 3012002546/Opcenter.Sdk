namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The acquisition mode field is used to set the mode in which the data is acquired.
/// </summary>
public enum TagAcquisitionMode
{
    /// <summary>
    /// The required data is retrieved continuously at defined intervals.
    /// </summary>
    CyclicContinuous = 1,

    /// <summary>
    /// The acquisition mode has not been specified. Default: OnChange.
    /// </summary>
    Undefined = 0,

    /// <summary>
    /// The required data is retrieved whenever changes occur.
    /// </summary>
    OnChange = 2
}
