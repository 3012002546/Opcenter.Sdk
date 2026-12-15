using Opcenter.Sdk.Librarys.EQU_OP.Entities;

namespace Opcenter.Sdk.Librarys.EquipAllocation_OP.Facets;

/// <summary>
/// The EquipmentAllocationProperties facet published by EquipAllocation_OP for Equipment.
/// </summary>
public interface IEquipmentAllocationProperties : IEquipmentFacet
{
    /// <summary>
    /// The natural key identifier of the associated Entity. Maximum length: 255
    /// </summary>
    string? AllocatedEntityNId { get; }

    /// <summary>
    /// The AllocatedEntityRevision value.
    /// </summary>
    string? AllocatedEntityRevision { get; }

    /// <summary>
    /// The type of the associated Entity. Maximum length: 255
    /// </summary>
    string? AllocatedEntityType { get; }

    /// <summary>
    /// The identifier of the state machine on which the system will rely on, in order to manage the
    /// allocation state of the piece of equipment (respective to this Equipment Configuration). Maximum
    /// length: 255
    /// </summary>
    string? AllocationStateMachineNId { get; }
}

/// <summary>
/// The EquipAllocation_OP extension of Equipment.
/// </summary>
public sealed class EquipmentAllocationProperties : EquipmentFacet, IEquipmentAllocationProperties
{
    /// <inheritdoc />
    public string? AllocatedEntityNId { get; set; }

    /// <inheritdoc />
    public string? AllocatedEntityRevision { get; set; }

    /// <inheritdoc />
    public string? AllocatedEntityType { get; set; }

    /// <inheritdoc />
    public string? AllocationStateMachineNId { get; set; }
}
