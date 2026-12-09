namespace Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Reading;

/// <summary>
/// Represents the SignalRuleStatus_Siemens_SimaticIT_MasterData_SGN_MS_MSModel_Types value used by Opcenter.
/// </summary>
public class SignalRuleStatus_Siemens_SimaticIT_MasterData_SGN_MS_MSModel_Types
{
    /// <summary>
    /// The Opcenter Dirty input field.
    /// </summary>
    public bool? Dirty { get; set; }

    /// <summary>
    /// The Opcenter Ready input field.
    /// </summary>
    public bool? Ready { get; set; }

    /// <summary>
    /// The Opcenter Deployed input field.
    /// </summary>
    public bool? Deployed { get; set; }

    /// <summary>
    /// The Opcenter Dismissed input field.
    /// </summary>
    public bool? Dismissed { get; set; }

    /// <summary>
    /// The Opcenter StartedOn input field.
    /// </summary>
    public DateTimeOffset? StartedOn { get; set; }
}
