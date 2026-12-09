namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the value of an existing Work Instruction Parameter.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateWorkInstructionParameterValue
    : AppCommandBase<UpdateWorkInstructionParameterValue, UpdateWorkInstructionParameterValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkInstructionParameterValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkInstructionParameterValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Parameter to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Parameter to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value to be updated to the Parameter. Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }
    }
}
