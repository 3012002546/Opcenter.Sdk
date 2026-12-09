namespace Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

/// <summary>
/// Parameter type descibing a Hazard and Safety Pictogram
/// </summary>
public class PictogramParameterType
{
    /// <summary>
    /// The icon in Blob format Maximum length: 1048576
    /// </summary>
    public byte[] Icon { get; set; } = null!;

    /// <summary>
    /// The Name of the Pictogram Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The natural identifier of the Pictogram Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The international standard the pictogram is based on.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.PictogramTypes? Type { get; set; }

    /// <summary>
    /// The description of the pictogram Maximum length: 255
    /// </summary>
    public string? Description { get; set; }
}
