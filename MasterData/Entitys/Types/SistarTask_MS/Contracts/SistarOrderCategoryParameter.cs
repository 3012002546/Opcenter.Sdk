using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.SistarTask_MS.Contracts;

/// <summary>
/// Use this parameter type to define an MES Parameter associated with a Sistar Catedory Parameter.
/// </summary>
public class SistarOrderCategoryParameter
{
    /// <summary>
    /// The name associated with the Site in the Batch system. Maximum length: 255
    /// </summary>
    public string? SiteName { get; set; }

    /// <summary>
    /// The identifier of the Site in the Batch system.
    /// </summary>
    public int? SiteNo { get; set; }

    /// <summary>
    /// The name associated with the Area in the Batch system. Maximum length: 255
    /// </summary>
    public string? AreaName { get; set; }

    /// <summary>
    /// The identifier of the Area in the Batch system.
    /// </summary>
    public int? AreaNo { get; set; }

    /// <summary>
    /// The name associated with the Recipe Category Name in the Batch system. Maximum length: 255
    /// </summary>
    public string? RecCatName { get; set; }

    /// <summary>
    /// The identifier of the Recipe Category in the Batch system.
    /// </summary>
    public int? RecCatNo { get; set; }

    /// <summary>
    /// The name associated with the Parameter in the Batch system. Maximum length: 255
    /// </summary>
    public string? ParamName { get; set; }

    /// <summary>
    /// The position of the Parameter in the Sistar Order Category.
    /// </summary>
    public int? ParamPos { get; set; }

    /// <summary>
    /// The visible name associated with the Parameter in the Batch system. Maximum length: Max
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// The MES Data Type of the Parameter.
    /// </summary>
    public SupportedTypes MESParamType { get; set; }

    /// <summary>
    /// The MES natural key identifier of the Parameter. Maximum length: 255
    /// </summary>
    public string MESParamNId { get; set; } = string.Empty;

    /// <summary>
    /// The MES default value of the Parameter. Maximum length: Max
    /// </summary>
    public string? MESDefaultParamValue { get; set; }
}
