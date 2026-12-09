using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.CT_MS.Contracts;

/// <summary>
/// Use this data structure each time you want to retrieve or to modify the properties of a
/// SBTaskDefinitionParameter.
/// </summary>
public class SBTaskDefinitionParameterType
{
    /// <summary>
    /// The natural identifier of the SIMATIC BATCH Task Definition parameter. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the SIMATIC BATCH Task Definition parameter. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The SIMATIC BATCH parameter unique identifier. Maximum length: 255
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// The data type of the parameter.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// The value of the parameter. Maximum length: 512
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The parameter data type in the Control System. Maximum length: 255
    /// </summary>
    public string? DataType { get; set; }

    /// <summary>
    /// The code which uniquely identifies the datatype in SIMATIC BATCH. Maximum length: 255
    /// </summary>
    public string? DataTypeId { get; set; }

    /// <summary>
    /// Identifies how the Control System uses the parameters. Possible values are PO (Process Output), PI
    /// (Process Input), PP (Process Parameter). Maximum length: 255
    /// </summary>
    public string? UsageType { get; set; }

    /// <summary>
    /// If the UsageType property is set to PO or PI the added parameter identifies a material. This property
    /// is the Material name. Maximum length: 255
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The identifier of the material assigned by the Control System. Maximum length: 255
    /// </summary>
    public string? MaterialCode { get; set; }

    /// <summary>
    /// The name of the unit of measure used to express the value of the parameter. Maximum length: 255
    /// </summary>
    public string? UoMName { get; set; }

    /// <summary>
    /// The minimum value the parameter can assume. Maximum length: Max
    /// </summary>
    public string? LowerValue { get; set; }

    /// <summary>
    /// The maximum value the parameter can assume. Maximum length: Max
    /// </summary>
    public string? UpperValue { get; set; }

    /// <summary>
    /// The desired or target value of the parameter. Maximum length: 512
    /// </summary>
    public string? SetPoint { get; set; }

    /// <summary>
    /// If TRUE, it is a Formula parameter; if FALSE it is a Master Recipe parameter.
    /// </summary>
    public bool? IsFormula { get; set; }
}
