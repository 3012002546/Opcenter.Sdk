using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents one Parameter linked to a Work Master. This Parameter is an instance of a Catalog Parameter:
/// its Target Value can be overridden.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkMasterHeaderParameter : Entity<WorkMasterHeaderParameter>
{
    /// <summary>
    /// The Work Master whose Header Parameter is going to be defined.
    /// </summary>
    public WorkMaster? WorkMaster { get; set; }

    /// <summary>
    /// The catalog from which you choose the parameter. Part of the logical key in the Opcenter model.
    /// </summary>
    public ParametersCatalogue? CatalogueParameter { get; set; }

    /// <summary>
    /// The natural identifier of the Work Master Header Parameter. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Master Header Parameter.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Additional information on the Work Master Header Parameter.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The default target value of the Work Master Header Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The data type of the Work Master Header Parameter. Default: String
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used to express the target value. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// Specifies if the Target Value must be scaled (according to the Order or Work Master/Work Order
    /// Quantity) before to start the process.
    /// </summary>
    public bool? IsScaled { get; set; }

    /// <summary>
    /// Defines if the Limits and Tolerances are expressed in % instead of parameter UoM.
    /// </summary>
    public bool? IsLimitsInPercentage { get; set; }

    /// <summary>
    /// Lowest Limit of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Highest Limit of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// Lowest Tolerance of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// Highest Tolerance of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record. Default: false
    /// </summary>
    public bool? TraceChangeDetails { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMaster.
    /// </summary>
    public Guid? WorkMaster_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CatalogueParameter.
    /// </summary>
    public Guid? CatalogueParameter_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMaster used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMaster_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related ParametersCatalogue used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? CatalogueParameter_IsDeleted { get; set; }
}
