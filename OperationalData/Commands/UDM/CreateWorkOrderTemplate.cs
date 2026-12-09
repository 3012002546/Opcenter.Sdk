namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Creates a Work Order Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class CreateWorkOrderTemplate
    : AppCommandBase<CreateWorkOrderTemplate, CreateWorkOrderTemplate.Request, CreateWorkOrderTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrderTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrderTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Work Order Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Work Order Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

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
        /// Indicates if the Work Order Template is set as Default.
        /// </summary>
        public bool? IsDefault { get; init; }
    }

    /// <summary>
    /// The result returned by CreateWorkOrderTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Work Order Template created.
        /// </summary>
        public Guid? WorkOrderTemplateId { get; init; }
    }
}
