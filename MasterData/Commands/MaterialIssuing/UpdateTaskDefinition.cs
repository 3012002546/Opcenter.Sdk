using Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.MaterialIssuing;

/// <summary>
/// Updates an existing Task Definition.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class UpdateTaskDefinition
    : AppCommandBase<UpdateTaskDefinition, UpdateTaskDefinition.Request, UpdateTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition to be updated.
        /// </param>
        /// <param name="parameters">
        /// List of Parameters to be added to the Task Definition.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterParameterType> parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);

            Id = id;
            Parameters = parameters;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Task Definition.
        /// </summary>
        public List<TaskDefinitionParameterParameterType> Parameters { get; }
    }

    /// <summary>
    /// The result returned by UpdateTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
