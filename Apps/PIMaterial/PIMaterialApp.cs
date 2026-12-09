using PIMaterial_MS = Opcenter.Sdk.Librarys.PIMaterial_MS.Entities;
using PIMaterial_MTUOperationMaterial = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUOperationMaterial;
using PIMaterial_MTUOperationTracking = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUOperationTracking;
using PIMaterial_MTUOperationTrackingProperty = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUOperationTrackingProperty;
using PIMaterial_MTUOperationType = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUOperationType;
using PIMaterial_MTUTrackingInconsistency = Opcenter.Sdk.Librarys.PITnT_OP.Entities.MTUTrackingInconsistency;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the PIMaterial App.
/// </summary>
public static class PIMaterialApp
{
    /// <summary>
    /// Queries the PIMaterial_MTUOperationMaterial entity set.
    /// </summary>
    public static ODataEntitySet<PIMaterial_MTUOperationMaterial> MTUOperationMaterials { get; } = new(OpcenterApps.PIMaterial, nameof(PIMaterial_MTUOperationMaterial));

    /// <summary>
    /// Queries the PIMaterial_MTUOperationTrackingProperty entity set.
    /// </summary>
    public static ODataEntitySet<PIMaterial_MTUOperationTrackingProperty> MTUOperationTrackingProperties { get; } = new(OpcenterApps.PIMaterial, nameof(PIMaterial_MTUOperationTrackingProperty));

    /// <summary>
    /// Queries the PIMaterial_MTUOperationTracking entity set.
    /// </summary>
    public static ODataEntitySet<PIMaterial_MTUOperationTracking> MTUOperationTrackings { get; } = new(OpcenterApps.PIMaterial, nameof(PIMaterial_MTUOperationTracking));

    /// <summary>
    /// Queries the PIMaterial_MTUOperationType entity set.
    /// </summary>
    public static ODataEntitySet<PIMaterial_MTUOperationType> MTUOperationTypes { get; } = new(OpcenterApps.PIMaterial, nameof(PIMaterial_MTUOperationType));

    /// <summary>
    /// Queries the PIMaterial_MTUTrackingInconsistency entity set.
    /// </summary>
    public static ODataEntitySet<PIMaterial_MTUTrackingInconsistency> MTUTrackingInconsistencies { get; } = new(OpcenterApps.PIMaterial, nameof(PIMaterial_MTUTrackingInconsistency));

    /// <summary>
    /// Queries the PIMaterial_MaterialPropertyAttribute entity set.
    /// </summary>
    public static ODataEntitySet<PIMaterial_MS.PIMaterial_MaterialPropertyAttribute> PIMaterial_MaterialPropertyAttributes { get; } = new(OpcenterApps.PIMaterial, nameof(PIMaterial_MS.PIMaterial_MaterialPropertyAttribute));
}
