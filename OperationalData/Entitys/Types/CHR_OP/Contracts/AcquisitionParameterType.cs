namespace Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

/// <summary>
/// Represents the AcquisitionParameterType value used by Opcenter.
/// </summary>
public class AcquisitionParameterType
{
    /// <summary>
    /// The Opcenter Id input field.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The Opcenter AcquisitionBehavior input field.
    /// </summary>
    public AcquisitionBehaviour AcquisitionBehavior { get; set; }
}
