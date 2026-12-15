using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents a Parameter Requirement of a Work Order Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderOperationParameterSpecification : Entity<WorkOrderOperationParameterSpecification>
{
    private List<WorkOrderOperationParameterSpecificationFacet>? _facets;

    /// <summary>
    /// The natural identifier of the Operation Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterNId { get; set; }

    /// <summary>
    /// The name of the Operation Parameter.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// The description of the Operation Parameter.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The default target value of the Operation Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The data type of the Operation Parameter. Default: String
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// The natural identifier of the unit of measure used to express the target value. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The natural identifier of the Task. Maximum length: 255
    /// </summary>
    public string? TaskNId { get; set; }

    /// <summary>
    /// The natural identifier of the Task Parameter. Maximum length: 255
    /// </summary>
    public string? TaskParameterNId { get; set; }

    /// <summary>
    /// The Work Order Operation the Parameter Specification is associated to.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// The natural identifier of the Work Process. Maximum length: 255
    /// </summary>
    public string? WorkProcessNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Process Variable. Maximum length: 255
    /// </summary>
    public string? WorkProcessVariableNId { get; set; }

    /// <summary>
    /// Lowest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Lowest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// Highest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// Highest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit is
    /// reached during the process. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// Revision of the Process Definition. An empty field implies the use of the current revision of the
    /// Process Definition.
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The actual value of the process parameter, i.e. the value that was actually used during the process
    /// execution. Maximum length: 255
    /// </summary>
    public string? ParameterActualValue { get; set; }

    /// <summary>
    /// The natural identifier of the piece of equipment where the Work Order Operation can be executed.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record.
    /// </summary>
    public bool? TraceChangeDetails { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperation.
    /// </summary>
    public Guid? WorkOrderOperation_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrderOperation used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrderOperation_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this WorkOrderOperationParameterSpecification. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.PICore)]
    public List<WorkOrderOperationParameterSpecificationFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<WorkOrderOperationParameterSpecification>.Attach(this, value);
    }
}
