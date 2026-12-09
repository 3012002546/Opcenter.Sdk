namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates a Process Definition starting from an imported BPMN model.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateProcessDefinitionByImport
    : AppCommandBase<UpdateProcessDefinitionByImport, UpdateProcessDefinitionByImport.Request, UpdateProcessDefinitionByImport.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessDefinitionByImport(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessDefinitionByImport.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be updated.
        /// </summary>
        public Guid Id { get; }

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
    /// The result returned by UpdateProcessDefinitionByImport.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the updated Process Defintion.
        /// </summary>
        public Guid? ProcessDefinitionId { get; init; }
    }
}
