namespace Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts;

/// <summary>
/// Identifies the repository type, either Local or Remote, where the file to be uploaded is located.
/// </summary>
public enum DocumentType
{
    /// <summary>
    /// The local repository type
    /// </summary>
    Local = 1,

    /// <summary>
    /// The remote repository type
    /// </summary>
    Remote
}
