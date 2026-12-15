using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.ATN_MS.Entities;

/// <summary>
/// Defines an automation parameter for the Automation Node Type.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class AutomationNodeTypeParameter : Entity<AutomationNodeTypeParameter>
{
    /// <summary>
    /// The natural key identifier of the automation parameter for the Automation Node Type. The only
    /// characters supported are alphanumeric and underscore. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The string representing the value of the Automation Node Type Parameter in case of Data Type Scalar.
    /// Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public AutomationNodeType? AutomationNodeType { get; set; }

    /// <summary>
    /// The available types for Automation Node Type Parameters, the default type is Scalar, otherwise it can
    /// be Array. Default: Scalar
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.ParameterType? ParameterType { get; set; }

    /// <summary>
    /// The string representing the values of the Automation Node Type Parameter in case of Data Type Array.
    /// Maximum length: Max
    /// </summary>
    public string? ParameterValues { get; set; }

    /// <summary>
    /// The type of the automation parameter value. Default: String
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.DataType? DataType { get; set; }

    /// <summary>
    /// If set to True, the Automation Parameter will not be connected to the field devices and it cannot be
    /// modified from the Automation Gateway Server and will assume the value specified in the Default Value
    /// field as a constant. Default: false
    /// </summary>
    public bool? IsStatic { get; set; }

    /// <summary>
    /// If set to True, it indicates that the value of the Automation Parameter is restored to its value
    /// directly prior to the restart of the automation system, for example due to a failure. Default: false
    /// </summary>
    public bool? IsPersistent { get; set; }

    /// <summary>
    /// The Opcenter AutomationNodeInstanceParameters field.
    /// </summary>
    public List<AutomationNodeInstanceParameter>? AutomationNodeInstanceParameters { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by AutomationNodeType.
    /// </summary>
    public Guid? AutomationNodeType_Id { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The minimum value of the automation parameter.
    /// Valid only for numeric data type. Maximum length: 255
    /// </summary>
    [PublishedIn(OpcenterApps.ProcessHistorian, OpcenterApps.WIForOPCUA)]
    public string? MinValue { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The maximum value of the automation parameter.
    /// Valid only for numeric data type. Maximum length: 255
    /// </summary>
    [PublishedIn(OpcenterApps.ProcessHistorian, OpcenterApps.WIForOPCUA)]
    public string? MaxValue { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The maximum length of the automation parameter.
    /// Valid only for string data type.
    /// </summary>
    [PublishedIn(OpcenterApps.ProcessHistorian, OpcenterApps.WIForOPCUA)]
    public int? MaxLength { get; set; }

    /// <summary>
    /// The logical deletion value of the related AutomationNodeType used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? AutomationNodeType_IsDeleted { get; set; }
}
