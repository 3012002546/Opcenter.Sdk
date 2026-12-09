namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Makes a copy of the given Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class CopyAutomationNodeInstance
    : AppCommandBase<CopyAutomationNodeInstance, CopyAutomationNodeInstance.Request, CopyAutomationNodeInstance.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyAutomationNodeInstance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyAutomationNodeInstance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceId">
        /// The primary key identifier of the source Automation Node Instance.
        /// </param>
        /// <param name="nId">
        /// The natural key identifier of the Automation Node Instance. Maximum length: 255
        /// </param>
        public Request(Guid sourceId, string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            SourceId = sourceId;
            NId = nId;
        }

        /// <summary>
        /// The primary key identifier of the source Automation Node Instance.
        /// </summary>
        public Guid SourceId { get; }

        /// <summary>
        /// The natural key identifier of the Automation Node Instance. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Automation Node Instance. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node Instance. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CopyAutomationNodeInstance.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Automation Node Instance.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
