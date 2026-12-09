namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Exports a Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class ExportProcessDefinition
    : AppCommandBase<ExportProcessDefinition, ExportProcessDefinition.Request, ExportProcessDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ExportProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ExportProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be exported.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be exported.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by ExportProcessDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The value Business Model Process Notation in XML format. Maximum length: Max
        /// </summary>
        public string? BPMNResult { get; init; }
    }
}
