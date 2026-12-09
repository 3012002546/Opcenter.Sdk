using Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.SGN_MS;

/// <summary>
/// Defines a Signal Rule.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public class SignalRule : Entity<SignalRule>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Signal Rule. Maximum length: 112 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Signal Rule.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Addition information on the Signal Rule.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Signal Rule template. The Default template is used whenever a
    /// template is not specified. Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// The current configuration status of the Signal Rule.
    /// </summary>
    public SignalRuleStatus_Siemens_SimaticIT_MasterData_SGN_MS_MSModel_Types? ConfigurationStatus { get; set; }

    /// <summary>
    /// The last error that occured in the Signal Rule. Maximum length: 2000
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// The source type of the Signal Rule. Maximum length: 25
    /// </summary>
    public string? SignalType { get; set; }

    /// <summary>
    /// The current runtime status of the Signal Rule. Maximum length: 25
    /// </summary>
    public string? RuntimeStatus { get; set; }

    /// <summary>
    /// The UTC date and time of last update of the configuration of the Signal Rule.
    /// </summary>
    public DateTimeOffset? LastConfigurationUpdate { get; set; }

    /// <summary>
    /// - Default: Never
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Reading.ExecutionHistoryEnum? ExecutionHistory { get; set; }

    /// <summary>
    /// Defines how the current Signal Rule is processed. Possible values are: Parallel, Sequential. Default:
    /// Parallel
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Reading.ExecutionModeEnum ExecutionMode { get; set; }

    /// <summary>
    /// The Opcenter HostSignalRuleRuntimeStatuses field.
    /// </summary>
    public List<HostSignalRuleRuntimeStatus>? HostSignalRuleRuntimeStatuses { get; set; }

    /// <summary>
    /// The Opcenter SignalRuleConfigurations field.
    /// </summary>
    public List<SignalRuleConfiguration>? SignalRuleConfigurations { get; set; }
}
