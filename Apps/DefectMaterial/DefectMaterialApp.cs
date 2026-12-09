using DEF_MAT_MS = Opcenter.Sdk.Librarys.DEF_MAT_MS.Entities;
using DefectMaterial_Material = Opcenter.Sdk.Librarys.MAT_MS.Entities.Material;
using DefectMaterial_MaterialGroup = Opcenter.Sdk.Librarys.MAT_MS.Entities.MaterialGroup;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the DefectMaterial App.
/// </summary>
public static class DefectMaterialApp
{
    /// <summary>
    /// Queries the DefectMaterial_FailureMaterialAssociation entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MAT_MS.DefectMaterial_FailureMaterialAssociation> DefectMaterial_FailureMaterialAssociations { get; } = new(OpcenterApps.DefectMaterial, nameof(DEF_MAT_MS.DefectMaterial_FailureMaterialAssociation));

    /// <summary>
    /// Queries the DefectMaterial_MaterialGroup entity set.
    /// </summary>
    public static ODataEntitySet<DefectMaterial_MaterialGroup> MaterialGroups { get; } = new(OpcenterApps.DefectMaterial, nameof(DefectMaterial_MaterialGroup));

    /// <summary>
    /// Queries the DefectMaterial_Material entity set.
    /// </summary>
    public static ODataEntitySet<DefectMaterial_Material> Materials { get; } = new(OpcenterApps.DefectMaterial, nameof(DefectMaterial_Material));
}
