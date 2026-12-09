namespace Opcenter.Sdk.MasterData.Entitys.Types.Foundation;

/// <summary>
/// Describes a file element.
/// </summary>
public class File : Entity
{
    /// <summary>
    /// The file name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The file type.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The container folder.
    /// </summary>
    public Folder? Folder { get; set; }

    /// <summary>
    /// The payload size.
    /// </summary>
    public long? PayloadSize { get; set; }

    /// <summary>
    /// The user that created the file.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// The user that updated the file.
    /// </summary>
    public string? LastUpdatedBy { get; set; }
}
