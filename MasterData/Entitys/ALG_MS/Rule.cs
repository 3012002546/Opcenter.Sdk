namespace Opcenter.Sdk.MasterData.Entitys.ALG_MS;

/// <summary>
/// Defines a Rule for the maintenance configuration.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public class Rule : Entity<Rule>
{
    /// <summary>
    /// The Natural Key Identifier of the Rule. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Rule. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Rule. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Flag indicating if the Rule has been created by the system. If set to true, the Rule cannot be
    /// deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Indicates if the Rule is active or not.
    /// </summary>
    public bool? Active { get; set; }

    /// <summary>
    /// The Opcenter Schedule field.
    /// </summary>
    public List<Schedule>? Schedule { get; set; }

    /// <summary>
    /// The Opcenter CleaningCondition field.
    /// </summary>
    public List<CleaningCondition>? CleaningCondition { get; set; }
}
