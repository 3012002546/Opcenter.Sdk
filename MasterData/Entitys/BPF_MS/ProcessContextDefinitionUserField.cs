using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.BPF_MS;

/// <summary>
/// Defines a User Field that makes up a Work Process Context.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class ProcessContextDefinitionUserField : Entity<ProcessContextDefinitionUserField>
{
    /// <summary>
    /// The natural key identifier of the Process Context Definition User Field. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Process Context Definition User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public ProcessContextDefinition? ProcessContextDefinition { get; set; }

    /// <summary>
    /// The type of the Process Context Definition User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ProcessContextDefinition.
    /// </summary>
    public Guid? ProcessContextDefinition_Id { get; set; }
}
