namespace Opcenter.Sdk.OperationalData.Entitys.CHR_OP;

/// <summary>
/// Container of Runtime Characteristic Representations.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class RuntimeCharacteristicRepresentationContainer : Entity<RuntimeCharacteristicRepresentationContainer>
{
    /// <summary>
    /// Natural Identifier of the Runtime Characteristic Representation Container. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter RuntimeChrRepresentations field.
    /// </summary>
    public List<RuntimeCharacteristicRepresentation>? RuntimeChrRepresentations { get; set; }
}
