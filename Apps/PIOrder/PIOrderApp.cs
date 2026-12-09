using EQU_MS = Opcenter.Sdk.Librarys.EQU_MS.Entities;
using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;
using MAT_MS = Opcenter.Sdk.Librarys.MAT_MS.Entities;
using PIOrder_OP = Opcenter.Sdk.Librarys.PIOrder_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the PIOrder App.
/// </summary>
public static class PIOrderApp
{
    /// <summary>
    /// Queries the EquipmentConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<EQU_MS.EquipmentConfiguration> EquipmentConfigurations { get; } = new(OpcenterApps.PIOrder, nameof(EQU_MS.EquipmentConfiguration));

    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.PIOrder, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.PIOrder, nameof(MAT_MS.MaterialGroup));

    /// <summary>
    /// Queries the Material entity set.
    /// </summary>
    public static ODataEntitySet<MAT_MS.Material> Materials { get; } = new(OpcenterApps.PIOrder, nameof(MAT_MS.Material));

    /// <summary>
    /// Queries the OrderOperationEquipmentRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperationEquipmentRequirement> OrderOperationEquipmentRequirements { get; } = new(OpcenterApps.PIOrder, nameof(PIOrder_OP.OrderOperationEquipmentRequirement));

    /// <summary>
    /// Queries the OrderOperationMaterialRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperationMaterialRequirement> OrderOperationMaterialRequirements { get; } = new(OpcenterApps.PIOrder, nameof(PIOrder_OP.OrderOperationMaterialRequirement));

    /// <summary>
    /// Queries the OrderOperationParameterRequirement entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperationParameterRequirement> OrderOperationParameterRequirements { get; } = new(OpcenterApps.PIOrder, nameof(PIOrder_OP.OrderOperationParameterRequirement));

    /// <summary>
    /// Queries the OrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderOperation> OrderOperations { get; } = new(OpcenterApps.PIOrder, nameof(PIOrder_OP.OrderOperation));

    /// <summary>
    /// Queries the Order entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.Order> Orders { get; } = new(OpcenterApps.PIOrder, nameof(PIOrder_OP.Order));

    /// <summary>
    /// Queries the OrderUserField entity set.
    /// </summary>
    public static ODataEntitySet<PIOrder_OP.OrderUserField> OrderUserFields { get; } = new(OpcenterApps.PIOrder, nameof(PIOrder_OP.OrderUserField));
}
