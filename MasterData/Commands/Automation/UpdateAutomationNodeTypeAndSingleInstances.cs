using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Updates an Automation Node Type entity. Using this command, any Automation Node Instances present will be
/// updated one by one with no optimizations in terms of performance. This command should be used instead of
/// UpdateAutomationNodeType, if any of the aforementioned Automation Node Instances linked to the Automation
/// Node Type must be submitted in the same transaction.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class UpdateAutomationNodeTypeAndSingleInstances
    : AppCommandBase<UpdateAutomationNodeTypeAndSingleInstances, UpdateAutomationNodeTypeAndSingleInstances.Request, UpdateAutomationNodeTypeAndSingleInstances.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateAutomationNodeTypeAndSingleInstances(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateAutomationNodeTypeAndSingleInstances.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Automation Node Type. The only characters supported are alphanumeric and
        /// underscore. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of Automation Node Type Parameters to be added.
        /// </summary>
        public List<ParameterParameterType>? Parameters { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateAutomationNodeTypeAndSingleInstances.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the new Automation Node Type Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
