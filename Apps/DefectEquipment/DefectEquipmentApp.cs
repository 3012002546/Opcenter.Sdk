using DEF_EQU_MS = Opcenter.Sdk.Librarys.DEF_EQU_MS.Entities;
using DefectEquipment_EquipmentConfiguration = Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfiguration;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the DefectEquipment App.
/// </summary>
public static class DefectEquipmentApp
{
    /// <summary>
    /// Queries the DefectEquipment_FailureEquipmentConfigurationAssociation entity set.
    /// </summary>
    public static ODataEntitySet<DEF_EQU_MS.DefectEquipment_FailureEquipmentConfigurationAssociation> DefectEquipment_FailureEquipmentConfigurationAssociations { get; } = new(OpcenterApps.DefectEquipment, nameof(DEF_EQU_MS.DefectEquipment_FailureEquipmentConfigurationAssociation));

    /// <summary>
    /// Queries the DefectEquipment_EquipmentConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<DefectEquipment_EquipmentConfiguration> EquipmentConfigurations { get; } = new(OpcenterApps.DefectEquipment, nameof(DefectEquipment_EquipmentConfiguration));
}
