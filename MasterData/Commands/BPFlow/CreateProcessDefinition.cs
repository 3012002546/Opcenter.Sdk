using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Creates a new Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CreateProcessDefinition
    : AppCommandBase<CreateProcessDefinition, CreateProcessDefinition.Request, CreateProcessDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Process Definition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Process Definition. Maximum length: 128.
        /// </param>
        /// <param name="useDefaultTemplate">
        /// Indicates if the default template has to be used in order to create the Process Defintion.
        /// </param>
        public Request(string nId, string revision, bool useDefaultTemplate)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
            UseDefaultTemplate = useDefaultTemplate;
        }

        /// <summary>
        /// The natural key identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The revision of the Process Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The natural key identifier of the Process DefinitionTemplate. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The name assigned to the Process Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Process Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Process Definition.
        /// </summary>
        public List<TaskDefinitionParameterParameterType>? Parameters { get; init; }

        /// <summary>
        /// Indicates if the default template has to be used in order to create the Process Defintion.
        /// </summary>
        public bool UseDefaultTemplate { get; }
    }

    /// <summary>
    /// The result returned by CreateProcessDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Process Definition.
        /// </summary>
        public Guid? ProcessDefinitionId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
