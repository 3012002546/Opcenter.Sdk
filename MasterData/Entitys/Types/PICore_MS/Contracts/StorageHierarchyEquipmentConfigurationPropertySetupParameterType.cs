namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type to define how the Storage Hierachy Equipment Configuration Properties must be
/// applied to the Equipment and its children.
/// </summary>
public class StorageHierarchyEquipmentConfigurationPropertySetupParameterType
{
    /// <summary>
    /// The natural identifier of the Equipment Configuration. Maximum length: 255
    /// </summary>
    public string EquipmentConfigurationNId { get; set; } = string.Empty;

    /// <summary>
    /// TRUE if the Equipment Configuration must be applied to the Equipment children; FALSE otherwise.
    /// </summary>
    public bool? ApplyCascading { get; set; }

    /// <summary>
    /// TRUE if the Equipment Configuration must not be applied to the Equipment; FALSE otherwise.
    /// </summary>
    public bool? ExcludeRoot { get; set; }
}
