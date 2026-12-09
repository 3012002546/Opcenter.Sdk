namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Creates an Automation Node Type entity.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class CreateAutomationNodeType
    : AppCommandBase<CreateAutomationNodeType, CreateAutomationNodeType.Request, CreateAutomationNodeType.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAutomationNodeType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAutomationNodeType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Automation Node Type. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Automation Node Type. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Automation Node Type. The only characters supported are alphanumeric and
        /// underscore. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAutomationNodeType.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Automation Node Type.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
