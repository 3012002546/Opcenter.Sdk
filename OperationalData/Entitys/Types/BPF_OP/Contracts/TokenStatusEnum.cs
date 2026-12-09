namespace Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts;

/// <summary>
/// Defines the TokenStatusEnum values used by Opcenter.
/// </summary>
public enum TokenStatusEnum
{
    /// <summary>
    /// The Opcenter Ready value.
    /// </summary>
    Ready = 1,

    /// <summary>
    /// The Opcenter Activated value.
    /// </summary>
    Activated,

    /// <summary>
    /// The Opcenter Consumed value.
    /// </summary>
    Consumed,

    /// <summary>
    /// The Opcenter Error value.
    /// </summary>
    Error,

    /// <summary>
    /// The Opcenter Paused value.
    /// </summary>
    Paused,

    /// <summary>
    /// The Opcenter Canceled value.
    /// </summary>
    Canceled,

    /// <summary>
    /// The Opcenter Deactivated value.
    /// </summary>
    Deactivated,

    /// <summary>
    /// The Opcenter Dismissed value.
    /// </summary>
    Dismissed
}
