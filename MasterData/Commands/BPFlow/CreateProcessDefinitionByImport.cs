namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Creates a Process Definition starting from an imported BPMN model.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CreateProcessDefinitionByImport
    : AppCommandBase<CreateProcessDefinitionByImport, CreateProcessDefinitionByImport.Request, CreateProcessDefinitionByImport.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateProcessDefinitionByImport(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateProcessDefinitionByImport.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="revision">
        /// The revision of the Process Definition. Maximum length: 128.
        /// </param>
        public Request(string revision)
        {
            ArgumentNullException.ThrowIfNull(revision);

            Revision = revision;
        }

        /// <summary>
        /// The natural key identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The revision of the Process Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The name assigned to the Process Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Process Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The value Business Model Process Notation in XML format. Maximum length: 2147483647
        /// </summary>
        public string? Model { get; init; }
    }

    /// <summary>
    /// The result returned by CreateProcessDefinitionByImport.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Process Definition.
        /// </summary>
        public Guid? ProcessDefinitionId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? AreDeprecatedPropertiesRemoved { get; init; }
    }
}
