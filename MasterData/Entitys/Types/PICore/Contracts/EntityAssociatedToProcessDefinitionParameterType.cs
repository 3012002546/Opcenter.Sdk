namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts;

/// <summary>
/// Use this parameter type to define an entity associated to process definitions.
/// </summary>
public class EntityAssociatedToProcessDefinitionParameterType : Entity
{
    /// <summary>
    /// NId of the entity. Maximum length: 255
    /// </summary>
    public string? EntityNId { get; set; }

    /// <summary>
    /// Revision of the entity.
    /// </summary>
    public string? EntityRevision { get; set; }

    /// <summary>
    /// Type of the entity. Maximum length: 255
    /// </summary>
    public string? AssociatedType { get; set; }
}
