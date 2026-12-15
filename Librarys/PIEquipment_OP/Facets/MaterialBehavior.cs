using Opcenter.Sdk.Librarys.EQU_OP.Entities;

namespace Opcenter.Sdk.Librarys.PIEquipment_OP.Facets;

/// <summary>
/// The MaterialBehavior facet published by PIEquipment_OP for Equipment.
/// </summary>
public interface IMaterialBehavior : IEquipmentFacet
{
    /// <summary>
    /// The natural key identifier of the Material Behavior to be applied. Maximum length: 255
    /// </summary>
    string? MaterialBehaviorTypeNId { get; }
}

/// <summary>
/// The PIEquipment_OP extension of Equipment.
/// </summary>
public sealed class MaterialBehavior : EquipmentFacet, IMaterialBehavior
{
    /// <inheritdoc />
    public string? MaterialBehaviorTypeNId { get; set; }
}
