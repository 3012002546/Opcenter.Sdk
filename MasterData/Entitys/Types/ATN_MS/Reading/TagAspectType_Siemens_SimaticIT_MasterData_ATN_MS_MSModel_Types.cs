namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

/// <summary>
/// Represents the TagAspectType_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types value used by Opcenter.
/// </summary>
public class TagAspectType_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types
{
    /// <summary>
    /// The Opcenter ChannelNId input field.
    /// </summary>
    public string? ChannelNId { get; set; }

    /// <summary>
    /// The Opcenter Address input field.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// The Opcenter AcquisitionCycleNId input field.
    /// </summary>
    public string? AcquisitionCycleNId { get; set; }

    /// <summary>
    /// The Opcenter DeltaValue input field.
    /// </summary>
    public long? DeltaValue { get; set; }

    /// <summary>
    /// The Opcenter SmoothingMode input field.
    /// </summary>
    public TagSmoothingMode? SmoothingMode { get; set; }

    /// <summary>
    /// The Opcenter AcquisitionMode input field.
    /// </summary>
    public TagAcquisitionMode? AcquisitionMode { get; set; }

    /// <summary>
    /// The Opcenter AddressType input field.
    /// </summary>
    public TagAddressType? AddressType { get; set; }

    /// <summary>
    /// The Opcenter Delta input field.
    /// </summary>
    public decimal? Delta { get; set; }
}
