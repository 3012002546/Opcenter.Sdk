using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.PIOrder_OP.Apps.PICore;

/// <summary>
/// Represents a custom property of the Order. the property extends the Order data, storing information.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OrderUserField : Entity<OrderUserField>
{
    /// <summary>
    /// The natural key identifier of the User Field. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the User Field. Default: String
    /// </summary>
    public SupportedTypes? UserFieldType { get; set; }

    /// <summary>
    /// The value assigned to the User Field. Maximum length: 255
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// The Order the User Field is assigned to.
    /// </summary>
    public Order? Order { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Order.
    /// </summary>
    public Guid? Order_Id { get; set; }
}
