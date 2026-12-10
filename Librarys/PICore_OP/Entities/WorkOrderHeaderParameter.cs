using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// Represents the set of Header Parameters of a Wok Order. The parameters are inherited from the Work Master,
/// starting from which the Work Order has been created.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkOrderHeaderParameter : Entity<WorkOrderHeaderParameter>
{
    /// <summary>
    /// The natural key identifier of the parameter. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the parameter associated to the Work Order.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Additional information on the Parameter.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The default target value of the work order parameter. Maximum length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The data type of the work order parameter. Default: String
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// The natural identifier of the unit of measure used to express the target value of the parameter.
    /// Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The Work Order the Parameter is associated to.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.UDM_OP.Entities.WorkOrder? WorkOrder { get; set; }

    /// <summary>
    /// Lowest Limit of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Lowest Tolerance of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// Highest Limit of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// Highest Tolerance of the Parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// The Actual value of the process Parameter, i.e. the value that was actually used during the process
    /// execution. Maximum length: 255
    /// </summary>
    public string? ParameterActualValue { get; set; }

    /// <summary>
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record.
    /// </summary>
    public bool? TraceChangeDetails { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrder.
    /// </summary>
    public Guid? WorkOrder_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkOrder used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkOrder_IsDeleted { get; set; }
}
