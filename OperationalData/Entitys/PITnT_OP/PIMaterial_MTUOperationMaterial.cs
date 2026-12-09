namespace Opcenter.Sdk.OperationalData.Entitys.PITnT_OP;

/// <summary>
/// Represents a set of information on the material tracked during the manufacturing operation. It is linked
/// to the MTUOperationTracking entity.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public class PIMaterial_MTUOperationMaterial : Entity<PIMaterial_MTUOperationMaterial>
{
    /// <summary>
    /// The natural identifier of the material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// The name of the material.
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The revision of the material.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The Opcenter MTUOperationsSource field.
    /// </summary>
    public List<PIMaterial_MTUOperationTracking>? MTUOperationsSource { get; set; }

    /// <summary>
    /// The Opcenter MTUOperationsDestination field.
    /// </summary>
    public List<PIMaterial_MTUOperationTracking>? MTUOperationsDestination { get; set; }
}
