namespace Opcenter.Sdk.MasterData.Entitys.HNS_MS;

/// <summary>
/// Defines a Hazard And Safety Pictogram.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public class HazardAndSafetyPictogram : Entity<HazardAndSafetyPictogram>
{
    /// <summary>
    /// The natural key identifier of the Hazard And Safety Pictogram. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Hazard And Safety Pictogram. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The additional information about the Hazard And Safety Pictogram. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Icon.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.Foundation.File? Icon_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Icon_Id.
    /// </summary>
    public Guid? Icon_Id_Id { get; set; }

    /// <summary>
    /// The type of the Hazard And Safety Pictogram.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Reading.PictogramTypes Type { get; set; }

    /// <summary>
    /// The Opcenter PictogramsOfConfiguration field.
    /// </summary>
    public List<HazardAndSafetyPictogramsOfConfiguration>? PictogramsOfConfiguration { get; set; }
}
