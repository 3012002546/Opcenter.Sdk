namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Set of properties which identifies a batch engineering item (either a Master Recipe or a Formula).
/// </summary>
public class BatchHeaderInfo
{
    /// <summary>
    /// The name of the PCell. Maximum length: 255
    /// </summary>
    public string? PCellName { get; set; }

    /// <summary>
    /// The Handle of the item. Maximum length: 255
    /// </summary>
    public string? Handle { get; set; }

    /// <summary>
    /// The Name of the item. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Version of the item. Maximum length: 255
    /// </summary>
    public string? Version { get; set; }
}
