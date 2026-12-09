namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Enables re editing an already confirmed Data Collection Work Instruction Step.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ReEditWorkInstructionStep
    : AppCommandBase<ReEditWorkInstructionStep, ReEditWorkInstructionStep.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReEditWorkInstructionStep(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReEditWorkInstructionStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Step to re-edit.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The Opcenter IdFlag0 input field.
        /// </summary>
        public bool? IdFlag0 { get; init; }

        /// <summary>
        /// The primary key identifier of the Work Instruction Step to re-edit.
        /// </summary>
        public Guid Id { get; }
    }
}
