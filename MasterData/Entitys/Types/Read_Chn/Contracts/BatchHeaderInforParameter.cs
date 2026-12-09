namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type when you want to manage the batch header parameters. It contains the set of
/// properties which identify a Batch engineering item (either a Master Recipe or a Formula) when requested by
/// a Command input argument.
/// </summary>
public class BatchHeaderInforParameter
{
    /// <summary>
    /// The name of the PCell. Maximum length: 255
    /// </summary>
    public string PCellName { get; set; } = string.Empty;

    /// <summary>
    /// The Handle of the item. Maximum length: 255
    /// </summary>
    public string? Handle { get; set; }

    /// <summary>
    /// The Name of the item. Maximum length: 255
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The Version of the item. Maximum length: 255
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Formula Category, when relevant. Maximum length: Max
    /// </summary>
    public string? Category { get; set; }
}
