namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Updates one or more properties of a Work Order Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateWorkOrderTemplate
    : AppCommandBase<UpdateWorkOrderTemplate, UpdateWorkOrderTemplate.Request, UpdateWorkOrderTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Template to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Template to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Work Order Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Order Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the Work
        /// Order created by the template, is based. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// List of the Work Order Template User Fields to be added.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts.UserFieldParameterType>? UserFields { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateWorkOrderTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Work Order Template User Fields.
        /// </summary>
        public List<Guid>? UserFieldIds { get; init; }
    }
}
