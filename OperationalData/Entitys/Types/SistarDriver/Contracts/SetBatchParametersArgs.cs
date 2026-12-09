namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the SetBatchParametersArgs value used by Opcenter.
/// </summary>
public class SetBatchParametersArgs
{
    /// <summary>
    /// The Opcenter BatchIdentifier input field.
    /// </summary>
    public BatchIdentifier? BatchIdentifier { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<SistarSetParameter>? Parameters { get; set; }
}
