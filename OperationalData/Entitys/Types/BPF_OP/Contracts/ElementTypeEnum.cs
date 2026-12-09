namespace Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts;

/// <summary>
/// Defines the ElementTypeEnum values used by Opcenter.
/// </summary>
public enum ElementTypeEnum
{
    /// <summary>
    /// The Opcenter Unknown value.
    /// </summary>
    Unknown,

    /// <summary>
    /// The Opcenter StartEvent value.
    /// </summary>
    StartEvent,

    /// <summary>
    /// The Opcenter EndEvent value.
    /// </summary>
    EndEvent,

    /// <summary>
    /// The Opcenter ThrowEvent value.
    /// </summary>
    ThrowEvent,

    /// <summary>
    /// The Opcenter CatchEvent value.
    /// </summary>
    CatchEvent,

    /// <summary>
    /// The Opcenter ParallelGateway value.
    /// </summary>
    ParallelGateway,

    /// <summary>
    /// The Opcenter InclusiveGateway value.
    /// </summary>
    InclusiveGateway,

    /// <summary>
    /// The Opcenter ExclusiveGateway value.
    /// </summary>
    ExclusiveGateway,

    /// <summary>
    /// The Opcenter CallActivity value.
    /// </summary>
    CallActivity,

    /// <summary>
    /// The Opcenter Task value.
    /// </summary>
    Task,

    /// <summary>
    /// The Opcenter UserTask value.
    /// </summary>
    UserTask,

    /// <summary>
    /// The Opcenter ManualTask value.
    /// </summary>
    ManualTask,

    /// <summary>
    /// The Opcenter ServiceTask value.
    /// </summary>
    ServiceTask,

    /// <summary>
    /// The Opcenter ScriptTask value.
    /// </summary>
    ScriptTask,

    /// <summary>
    /// The Opcenter BusinessRuleTask value.
    /// </summary>
    BusinessRuleTask,

    /// <summary>
    /// The Opcenter Sequence value.
    /// </summary>
    Sequence
}
