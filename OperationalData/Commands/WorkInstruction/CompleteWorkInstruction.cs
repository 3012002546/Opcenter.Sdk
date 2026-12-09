namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Completes a Work Instruction.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CompleteWorkInstruction
    : AppCommandBase<CompleteWorkInstruction, CompleteWorkInstruction.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CompleteWorkInstruction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CompleteWorkInstruction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction to be completed.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction to be completed.
        /// </summary>
        public Guid Id { get; }
    }
}
