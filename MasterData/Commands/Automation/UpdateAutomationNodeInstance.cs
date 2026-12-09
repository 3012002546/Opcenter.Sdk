using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Updates an Automation Node Instance entity.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class UpdateAutomationNodeInstance
    : AppCommandBase<UpdateAutomationNodeInstance, UpdateAutomationNodeInstance.Request, UpdateAutomationNodeInstance.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateAutomationNodeInstance(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateAutomationNodeInstance.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Instance to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Instance to be updated.
        /// </summary>
        public Guid Id { get; }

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
        /// List of Automation Node Instance Parameters to be updated.
        /// </summary>
        public List<ParameterInheritedParameterType>? Parameters { get; init; }

        /// <summary>
        /// The natural key identifier of the connection. Maximum length: 255
        /// </summary>
        public string? ChannelNId { get; init; }

        /// <summary>
        /// Indicates whether the address details needs to be retained when the ChannelNId is changed.
        /// </summary>
        public bool? IsAddressDetailRetained { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateAutomationNodeInstance.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the new Automation Node Instance Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
