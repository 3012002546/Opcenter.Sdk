using Opcenter.Sdk.Librarys.TSK_MS.Entities;

namespace Opcenter.Sdk.Librarys.EquipAllocation_MS.Facets;

/// <summary>
/// The EquipmentAllocationTaskDefinition facet published by EquipAllocation_MS for TaskDefinition.
/// </summary>
public interface IEquipmentAllocationTaskDefinition : ITaskDefinitionFacet
{
    /// <summary>
    /// Defines if the equipment allocation is performed from the Equipment Requirements of a Work Order
    /// Operation.
    /// </summary>
    bool? IsAllocationFromRequirements { get; }
}

/// <summary>
/// The EquipAllocation_MS extension of TaskDefinition.
/// </summary>
public sealed class EquipmentAllocationTaskDefinition : TaskDefinitionFacet, IEquipmentAllocationTaskDefinition
{
    /// <inheritdoc />
    public bool? IsAllocationFromRequirements { get; set; }
}
