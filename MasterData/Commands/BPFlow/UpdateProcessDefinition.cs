using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates an existing Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateProcessDefinition
    : AppCommandBase<UpdateProcessDefinition, UpdateProcessDefinition.Request, UpdateProcessDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessDefinition.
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
        /// List of Parameters to be added to the Process Definition.
        /// </summary>
        public List<TaskDefinitionParameterParameterType>? Parameters { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateProcessDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
