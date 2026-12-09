namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Updates the given Step Definition Transition. The command checks:
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class UpdateStepDefinitionTransition
    : AppCommandBase<UpdateStepDefinitionTransition, UpdateStepDefinitionTransition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStepDefinitionTransition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStepDefinitionTransition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Definition Transition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Definition Transition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Step Definition Transition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the Step Definition Transition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Step Definition that the Step Definition Transition will lead to
        /// after being executed. Maximum length: 255
        /// </summary>
        public string? DestinationStepDefinitionNId { get; init; }
    }
}
