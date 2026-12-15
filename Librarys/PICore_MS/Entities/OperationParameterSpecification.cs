using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// Represents the specification of a parameter required by a specific Operation in a Work Master. Each
/// operation parameter is taken from the system catalog.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationParameterSpecification : Entity<OperationParameterSpecification>
{
    private List<OperationParameterSpecificationFacet>? _facets;

    /// <summary>
    /// The natural identifier of the operation parameter. Maximum length: 255
    /// </summary>
    public string? ParameterNId { get; set; }

    /// <summary>
    /// The name assigned to the operation parameter.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Additional information on the operation parameter.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The default value of the operation parameter. At runtime, the value can be overridden. Maximum length:
    /// 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The data type of the operation parameter.
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used to express the target value. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The catalog from which you can choose the parameter.
    /// </summary>
    public ParametersCatalogue? CatalogueParameter { get; set; }

    /// <summary>
    /// The association between the Work Master Operation and the Operation Parameter Specifications.
    /// </summary>
    public WorkMasterOperation? WorkMasterOperation { get; set; }

    /// <summary>
    /// Highest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// Lowest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// Lowest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Highest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// Specifies if the target value must be scaled (according to the Order or Work Master/Work Order
    /// quantity) before to start the process.
    /// </summary>
    public bool? IsScaled { get; set; }

    /// <summary>
    /// Defines if the limits and tolerances are expressed in % instead of the value of ParameterUoMNId.
    /// </summary>
    public bool? IsLimitsInPercentage { get; set; }

    /// <summary>
    /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit is
    /// reached during the process. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// Revision of the Process Definition. Can be the current one. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation Parameter Specification. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record. Default: false
    /// </summary>
    public bool? TraceChangeDetails { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CatalogueParameter.
    /// </summary>
    public Guid? CatalogueParameter_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkMasterOperation.
    /// </summary>
    public Guid? WorkMasterOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related ParametersCatalogue used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? CatalogueParameter_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkMasterOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkMasterOperation_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this OperationParameterSpecification. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore)]
    public List<OperationParameterSpecificationFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<OperationParameterSpecification>.Attach(this, value);
    }
}
