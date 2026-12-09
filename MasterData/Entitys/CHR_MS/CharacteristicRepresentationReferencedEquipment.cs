namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS;

/// <summary>
/// Represents a Referenced Manufacturing Equipment fon an Inspection Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CharacteristicRepresentationReferencedEquipment : Entity<CharacteristicRepresentationReferencedEquipment>
{
    /// <summary>
    /// Composition that represents the linked referenced Manufacturing Equipment for a Characteristic
    /// Representation, if any.
    /// </summary>
    public CharacteristicRepresentation? CharacteristicRepresentation { get; set; }

    /// <summary>
    /// Natural identifier of the Manufacturing Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicRepresentation.
    /// </summary>
    public Guid? CharacteristicRepresentation_Id { get; set; }
}
