namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Full information related to entities defined in NumberingPatternEntity entity.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class NumberingPatternEntityInfo : Entity<NumberingPatternEntityInfo>
{
    /// <summary>
    /// The name of an App for which the Numbering Pattern creation will be enabled.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string AppName { get; set; } = string.Empty;

    /// <summary>
    /// The name of an Entity for which the Numbering Pattern creation will be enabled.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// The property of an Entity exposed from a particular App to be available for the
    /// Numbering Pattern creation.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string EntityProperty { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the entity referenced by NumberingPatternEntityNId.
    /// </summary>
    public Guid? NumberingPatternEntityNId_Id { get; set; }

    /// <summary>
    /// The natural key identifier of the Numbering Pattern Entity.
    /// </summary>
    public NumberingPatternEntity? NumberingPatternEntityNId { get; set; }
}
