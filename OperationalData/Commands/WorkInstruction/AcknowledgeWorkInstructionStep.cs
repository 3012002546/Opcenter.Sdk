namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Acknowledges a Work Instruction Step of type Acknowledge.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AcknowledgeWorkInstructionStep
    : AppCommandBase<AcknowledgeWorkInstructionStep, AcknowledgeWorkInstructionStep.Request, AcknowledgeWorkInstructionStep.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AcknowledgeWorkInstructionStep(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AcknowledgeWorkInstructionStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction to be acknowledged.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction to be acknowledged.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Contains the rich text markup of the Work Instruction which is required to accomplish the step.
        /// Maximum length: 2147483647 Maximum length: 2147483647
        /// </summary>
        public string? Instructions { get; init; }
    }

    /// <summary>
    /// The result returned by AcknowledgeWorkInstructionStep.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Indicates the acknowledgement date and time of the Work Instruction Step.
        /// </summary>
        public DateTimeOffset? AcknowledgeOn { get; init; }
    }
}
