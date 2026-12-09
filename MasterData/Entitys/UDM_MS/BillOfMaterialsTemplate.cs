namespace Opcenter.Sdk.MasterData.Entitys.UDM_MS;

/// <summary>
/// Defines a Bill of Materials Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class BillOfMaterialsTemplate : Entity<BillOfMaterialsTemplate>
{
    /// <summary>
    /// The Opcenter Name field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter NId field.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter IsDefault field.
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    public List<MasterDataTemplateUserField>? UserFields { get; set; }
}
