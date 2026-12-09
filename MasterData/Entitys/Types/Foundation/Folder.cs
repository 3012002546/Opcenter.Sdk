namespace Opcenter.Sdk.MasterData.Entitys.Types.Foundation;

/// <summary>
/// Describes a folder element.
/// </summary>
public class Folder : Entity
{
    /// <summary>
    /// The folder name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The parent folder.
    /// </summary>
    public Folder? ParentFolder { get; set; }
}
