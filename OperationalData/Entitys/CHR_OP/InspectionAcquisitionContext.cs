namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP;

/// <summary>
/// The Context of the Inspection Acquisition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class InspectionAcquisitionContext : Entity<InspectionAcquisitionContext>
{
    /// <summary>
    /// Natural identifier of the related Material. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// Revision of the related Material. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string MaterialRevision { get; set; } = string.Empty;

    /// <summary>
    /// Natural identifier of the related Equipment. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string EquipmentNId { get; set; } = string.Empty;

    /// <summary>
    /// Natural identifier of the related Characteristic Representation. Maximum length: 255
    /// </summary>
    public string? CharacteristicRepresentationNId { get; set; }

    /// <summary>
    /// Natural identifier of the related Runtime Characteristic Representation. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string RuntimeCharacteristicRepresentationNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter InspectionSamples field.
    /// </summary>
    public List<InspectionSample>? InspectionSamples { get; set; }
}
