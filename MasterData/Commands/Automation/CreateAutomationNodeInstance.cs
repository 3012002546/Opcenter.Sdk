namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Creates an Automation Node Instance entity.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class CreateAutomationNodeInstance
    : AppCommandBase<CreateAutomationNodeInstance, CreateAutomationNodeInstance.Request, CreateAutomationNodeInstance.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAutomationNodeInstance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAutomationNodeInstance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Automation Node Instance. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </param>
        /// <param name="automationNodeTypeId">
        /// The primary key identifier of the Automation Node Type to be linked to the Automation Node
        /// Instance.
        /// </param>
        public Request(string nId, Guid automationNodeTypeId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            AutomationNodeTypeId = automationNodeTypeId;
        }

        /// <summary>
        /// The natural key identifier of the Automation Node Instance. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Automation Node Instance. The only characters supported are alphanumeric
        /// and underscore. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node Instance. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the Automation Node Type to be linked to the Automation Node
        /// Instance.
        /// </summary>
        public Guid AutomationNodeTypeId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ChannelNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAutomationNodeInstance.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Automation Node Instance.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
