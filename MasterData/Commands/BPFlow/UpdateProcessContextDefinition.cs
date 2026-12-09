namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates a Process Context Defintion and optionally adds User Fields to it.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateProcessContextDefinition
    : AppCommandBase<UpdateProcessContextDefinition, UpdateProcessContextDefinition.Request, UpdateProcessContextDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessContextDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessContextDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Context Defintion to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Context Defintion to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name to be assigned to the Process Context Defintion . Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Process Context Defintion . Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of Process Context Defintion User Fields to be added.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.UserFieldParameterType>? UserFields { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateProcessContextDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Process Context Defintion User Fields.
        /// </summary>
        public List<Guid>? UserFieldIds { get; init; }
    }
}
