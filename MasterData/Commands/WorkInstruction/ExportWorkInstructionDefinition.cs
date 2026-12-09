namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Exports an existing Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ExportWorkInstructionDefinition
    : AppCommandBase<ExportWorkInstructionDefinition, ExportWorkInstructionDefinition.Request, ExportWorkInstructionDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ExportWorkInstructionDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ExportWorkInstructionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition to be exported.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition to be exported.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by ExportWorkInstructionDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The details of the Work Instruction Definition in JSON format. Maximum length: Max
        /// </summary>
        public string? JSONResult { get; init; }
    }
}
