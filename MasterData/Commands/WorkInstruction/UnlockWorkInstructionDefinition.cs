namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Unlocks an existing Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UnlockWorkInstructionDefinition
    : AppCommandBase<UnlockWorkInstructionDefinition, UnlockWorkInstructionDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlockWorkInstructionDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlockWorkInstructionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition to be unlocked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition to be unlocked.
        /// </summary>
        public Guid Id { get; }
    }
}
