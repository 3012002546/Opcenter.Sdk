namespace Opcenter.Sdk.OperationalData.Entitys.PITnT_OP;

/// <summary>
/// Represents the type of the operation that was executed. Predefined MTUOperationType names are:
/// CreateIdentity, MoveMTU, RemoveIdentity, Create and Delete.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public class PIMaterial_MTUOperationType : Entity<PIMaterial_MTUOperationType>
{
    /// <summary>
    /// The natural key identifier of the operation type. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the operation type.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the operation type.
    /// </summary>
    public string? Description { get; set; }
}
