using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Creates a new Process Template.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CreateProcessTemplate
    : AppCommandBase<CreateProcessTemplate, CreateProcessTemplate.Request, CreateProcessTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateProcessTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateProcessTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Process Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Process Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Process Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Process Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Process Template.
        /// </summary>
        public bool? IsDefault { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Process Template.
        /// </summary>
        public List<TaskDefinitionParameterParameterType>? Parameters { get; init; }
    }

    /// <summary>
    /// The result returned by CreateProcessTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Process Template.
        /// </summary>
        public Guid? ProcessTemplateId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
