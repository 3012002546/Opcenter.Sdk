namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Updates a Task Context Definition and optionally adds User Fields to it.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class UpdateTaskContextDefinition
    : AppCommandBase<UpdateTaskContextDefinition, UpdateTaskContextDefinition.Request, UpdateTaskContextDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateTaskContextDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateTaskContextDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Context Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Context Definition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Task Context Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description assigned to the Task Context Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The list of User Fields assigned to the Task Context Definition.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.UserFieldParameterType>? UserFields { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateTaskContextDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the User Field assigned to the Task Context Definition.
        /// </summary>
        public List<Guid>? UserFieldIds { get; init; }
    }
}
