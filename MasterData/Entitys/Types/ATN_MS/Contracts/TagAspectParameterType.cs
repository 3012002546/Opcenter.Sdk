namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The parameter type of the tag of the Automation Node Instance Parameters.
/// </summary>
public class TagAspectParameterType
{
    /// <summary>
    /// The natural key identifier of the connection. Maximum length: 255
    /// </summary>
    public string? ChannelNId { get; set; }

    /// <summary>
    /// The address of the node. Maximum length: 255
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// The natural key identifier of the Acquisition Cycle. Maximum length: 255
    /// </summary>
    public string? AcquisitionCycleNId { get; set; }

    /// <summary>
    /// Deprecated. The value to be applied for value-dependent smoothing.
    /// </summary>
    public long? DeltaValue { get; set; }

    /// <summary>
    /// The mode in which the smoothing rules will be applied.
    /// </summary>
    public TagSmoothingMode? SmoothingMode { get; set; }

    /// <summary>
    /// The mode in which the data acquisition will take place.
    /// </summary>
    public TagAcquisitionMode? AcquisitionMode { get; set; }

    /// <summary>
    /// The type of the address used to specify an item in the address space.
    /// </summary>
    public TagAddressType AddressType { get; set; }

    /// <summary>
    /// The value to be applied for value-dependent smoothing.
    /// </summary>
    public decimal? Delta { get; set; }
}
