using Opcenter.Sdk.Librarys.EQU_MS.Entities;

namespace Opcenter.Sdk.Librarys.EquipAllocation_MS.Facets;

/// <summary>
/// The EquipmentAllocationPropertiesConfiguration facet published by EquipAllocation_MS for
/// EquipmentConfiguration.
/// </summary>
public interface IEquipmentAllocationPropertiesConfiguration : IEquipmentConfigurationFacet
{
    /// <summary>
    /// The identifier of the state machine on which the system will rely on, in order to manage the
    /// allocation state of the piece of equipment (respective to this Equipment Configuration). Maximum
    /// length: 255
    /// </summary>
    string? AllocationStateMachineNId { get; }
}

/// <summary>
/// The EquipAllocation_MS extension of EquipmentConfiguration.
/// </summary>
public sealed class EquipmentAllocationPropertiesConfiguration : EquipmentConfigurationFacet, IEquipmentAllocationPropertiesConfiguration
{
    /// <inheritdoc />
    public string? AllocationStateMachineNId { get; set; }
}
