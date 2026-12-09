using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.PIOrder_OP;

/// <summary>
/// Defines an Order Operation Parameter Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public class OrderOperationParameterRequirement : Entity<OrderOperationParameterRequirement>
{
    /// <summary>
    /// The natural identifier of the Order Operation Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterNId { get; set; }

    /// <summary>
    /// The name of the Order Operation Parameter.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// The description of the Order Operation Parameter.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The default target value of the Order Operation Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The natural identifier of the unit of measure used to express the target value. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The data type of the Order Operation Parameter. Default: String
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OrderOperation? OrderOperation { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by OrderOperation.
    /// </summary>
    public Guid? OrderOperation_Id { get; set; }
}
