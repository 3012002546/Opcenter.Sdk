namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the AcquistionParameterType value used by Opcenter.
/// </summary>
public class AcquistionParameterType
{
    /// <summary>
    /// The Opcenter Id input field.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The Opcenter AcquisitionBehavior input field.
    /// </summary>
    public AcquisitionType AcquisitionBehavior { get; set; }
}
