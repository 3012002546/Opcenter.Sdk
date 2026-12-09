namespace Opcenter.Sdk.MasterData.Entitys.UDM_MS.Apps.PICore;

/// <summary>
/// Defines an element of a catalog of Operations.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class Operation : Entity<Operation>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Operation.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Operation.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the State Machine to which the Status of the Operation belongs. Maximum
    /// length: 255
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// The natural key identifier of the related Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter ProcessParameters field.
    /// </summary>
    public List<OperationUserField>? ProcessParameters { get; set; }
}
