namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type to retrieve the header parameter of Formulas or Master Recipes, by calling the
/// ReadMasterRecipeHeaderParameters or the ReadFormulaHeaderParameters command.
/// </summary>
public class ParameterGet
{
    /// <summary>
    /// The parameter identifier. Maximum length: 255
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// The Name of the Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Specifies wether the Parameter can be scaled.
    /// </summary>
    public bool? Scalable { get; set; }

    /// <summary>
    /// The Scaling identifier. Maximum length: 255
    /// </summary>
    public string? ScalingId { get; set; }

    /// <summary>
    /// The Scaling Name. Maximum length: 255
    /// </summary>
    public string? ScalingName { get; set; }

    /// <summary>
    /// The Cont segment identifier. Maximum length: 255
    /// </summary>
    public string? ContID { get; set; }

    /// <summary>
    /// The Term segment identifier. Maximum length: 255
    /// </summary>
    public string? TermID { get; set; }

    /// <summary>
    /// The Usage of the parameter. Allowed valuer are: PI, PO, PP. Maximum length: 255
    /// </summary>
    public string? ParameterUsage { get; set; }

    /// <summary>
    /// The Data Type identifier. Maximum length: 255
    /// </summary>
    public string? DataTypeId { get; set; }

    /// <summary>
    /// The name of the Data Type. Maximum length: 255
    /// </summary>
    public string? DataTypeName { get; set; }

    /// <summary>
    /// The Unit of Measure identifier. Maximum length: 255
    /// </summary>
    public string? UomId { get; set; }

    /// <summary>
    /// The Name of the Unit of Measure. Maximum length: 255
    /// </summary>
    public string? UomName { get; set; }

    /// <summary>
    /// The target value of the parameter. Maximum length: 255
    /// </summary>
    public string? SetPoint { get; set; }

    /// <summary>
    /// The identifier in SIMATIC BATCH of the target value of the parameter. Maximum length: 255
    /// </summary>
    public string? SetPointId { get; set; }

    /// <summary>
    /// The Actual Value of the Parameter. Maximum length: 255
    /// </summary>
    public string? ActualValue { get; set; }

    /// <summary>
    /// The identifier in SIMATIC BATCH of the actual value of the parameter. Maximum length: 255
    /// </summary>
    public string? ActualValueId { get; set; }

    /// <summary>
    /// The Low Limit Value for the Parameter. Maximum length: 255
    /// </summary>
    public string? LowValue { get; set; }

    /// <summary>
    /// The identifier in SIMATIC BATCH of the minimum value the parameter can assume. Maximum length: 255
    /// </summary>
    public string? LowValueId { get; set; }

    /// <summary>
    /// The High limit Value for the Parameter. Maximum length: 255
    /// </summary>
    public string? HiValue { get; set; }

    /// <summary>
    /// The identifier in SIMATIC BATCH of the maximum value the parameter can assume. Maximum length: 255
    /// </summary>
    public string? HiValueId { get; set; }

    /// <summary>
    /// The Material identifier. Maximum length: 255
    /// </summary>
    public string? MaterialId { get; set; }

    /// <summary>
    /// The code of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialCode { get; set; }

    /// <summary>
    /// The Name of the Material. Maximum length: 255
    /// </summary>
    public string? MaterialName { get; set; }
}
