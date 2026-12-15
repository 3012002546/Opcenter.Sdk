using Opcenter.Sdk.Librarys.TSK_OP.Entities;

namespace Opcenter.Sdk.Librarys.EquipAllocation_OP.Facets;

/// <summary>
/// The EquipmentAllocationTask facet published by EquipAllocation_OP for Task.
/// </summary>
public interface IEquipmentAllocationTask : ITaskFacet
{
    /// <summary>
    /// Defines if the equipment allocation is performed from the Equipment Requirements of a Work Order
    /// Operation.
    /// </summary>
    bool? IsAllocationFromRequirements { get; }
}

/// <summary>
/// The EquipAllocation_OP extension of Task.
/// </summary>
public sealed class EquipmentAllocationTask : TaskFacet, IEquipmentAllocationTask
{
    /// <inheritdoc />
    public bool? IsAllocationFromRequirements { get; set; }
}
