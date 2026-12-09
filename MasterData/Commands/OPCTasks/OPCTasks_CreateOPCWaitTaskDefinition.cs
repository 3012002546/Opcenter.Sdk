namespace Opcenter.Sdk.MasterData.Commands.OPCTasks;

/// <summary>
/// Creates a new OPCTask Definition designed for instantiating Tasks that can be used to wait until the value
/// of Automation Node Parameters has reached a predefined target. The parameters of the OPCTask Definition
/// are automatically created as copies of the parameters of the Automation Node Type provided in input, if
/// any.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public sealed class OPCTasks_CreateOPCWaitTaskDefinition
    : AppCommandBase<OPCTasks_CreateOPCWaitTaskDefinition, OPCTasks_CreateOPCWaitTaskDefinition.Request, OPCTasks_CreateOPCWaitTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public OPCTasks_CreateOPCWaitTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for OPCTasks_CreateOPCWaitTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the OPCTask Definition. Maximum length: 255
        /// </param>
        /// <param name="automationNodeTypeNId">
        /// The natural key identifier of the Automation Node Type. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the OPCTask Definition. Maximum length: 128.
        /// </param>
        public Request(string nId, string automationNodeTypeNId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(automationNodeTypeNId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            AutomationNodeTypeNId = automationNodeTypeNId;
            Revision = revision;
        }

        /// <summary>
        /// The natural identifier of the OPCTask Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the OPCTask Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the OPCTask Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Automation Node Type. Maximum length: 255
        /// </summary>
        public string AutomationNodeTypeNId { get; }

        /// <summary>
        /// The revision of the OPCTask Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by OPCTasks_CreateOPCWaitTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new OPCTask Definition.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
