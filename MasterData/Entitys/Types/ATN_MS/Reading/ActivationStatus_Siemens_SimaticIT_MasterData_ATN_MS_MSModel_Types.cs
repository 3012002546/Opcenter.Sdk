namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

/// <summary>
/// Represents the ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types value used by Opcenter.
/// </summary>
public class ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types
{
    /// <summary>
    /// The Opcenter Dirty input field.
    /// </summary>
    public bool? Dirty { get; set; }

    /// <summary>
    /// The Opcenter Activated input field.
    /// </summary>
    public bool? Activated { get; set; }

    /// <summary>
    /// The Opcenter Ready input field.
    /// </summary>
    public bool? Ready { get; set; }

    /// <summary>
    /// The Opcenter Dismissed input field.
    /// </summary>
    public bool? Dismissed { get; set; }

    /// <summary>
    /// The Opcenter ConfirmedOn input field.
    /// </summary>
    public DateTimeOffset? ConfirmedOn { get; set; }
}
