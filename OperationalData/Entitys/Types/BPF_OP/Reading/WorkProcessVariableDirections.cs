namespace Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Reading;

/// <summary>
/// Defines the WorkProcessVariableDirections values used by Opcenter.
/// </summary>
public enum WorkProcessVariableDirections
{
    /// <summary>
    /// The Opcenter Input value.
    /// </summary>
    Input = 1,

    /// <summary>
    /// The Opcenter Output value.
    /// </summary>
    Output,

    /// <summary>
    /// The Opcenter Local value.
    /// </summary>
    Local,

    /// <summary>
    /// The Opcenter System value.
    /// </summary>
    System,

    /// <summary>
    /// The Opcenter Context value.
    /// </summary>
    Context,

    /// <summary>
    /// The Opcenter Input_Output value.
    /// </summary>
    Input_Output
}
