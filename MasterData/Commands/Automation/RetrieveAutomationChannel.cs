using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Retrieves an Automation Channel
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class RetrieveAutomationChannel
    : AppCommandBase<RetrieveAutomationChannel, RetrieveAutomationChannel.Request, RetrieveAutomationChannel.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RetrieveAutomationChannel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RetrieveAutomationChannel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Channel to be retrieved.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Channel to be retrieved.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by RetrieveAutomationChannel.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The properties of the retrieved Automation Channel.
        /// </summary>
        public AutomationChannelParameterType? AutomationChannel { get; init; }
    }
}
