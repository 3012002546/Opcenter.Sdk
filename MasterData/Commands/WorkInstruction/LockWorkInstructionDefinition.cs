namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Locks an existing Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class LockWorkInstructionDefinition
    : AppCommandBase<LockWorkInstructionDefinition, LockWorkInstructionDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockWorkInstructionDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockWorkInstructionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
