using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.UDM_MS;

/// <summary>
/// Defines the User Field related to a Master Data Template entity.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class MasterDataTemplateUserField : Entity<MasterDataTemplateUserField>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public MasterDataTemplate? MasterDataTemplate { get; set; }

    /// <summary>
    /// The natural key identifier of the Master Data Template User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Master Data Template User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// The type of the Master Data Template User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MasterDataTemplate.
    /// </summary>
    public Guid? MasterDataTemplate_Id { get; set; }
}
