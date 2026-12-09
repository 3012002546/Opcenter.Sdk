using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates an existing Process Template.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateProcessTemplate
    : AppCommandBase<UpdateProcessTemplate, UpdateProcessTemplate.Request, UpdateProcessTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Template to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Template to be updated.
        /// </summary>
        public Guid Id { get; }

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
        public List<TaskDefinitionParameterParameterType>? Parameters { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateProcessTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
