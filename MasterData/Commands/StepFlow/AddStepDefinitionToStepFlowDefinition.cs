namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Adds a new Step Definition to a given Step Flow Definition, created from the given Step Template. The
/// command initiates a to-be-created Step Definition from the given Step Template. Then, the command creates
/// the Step Definition Transitions from Step Template Transitions of the given Step Template. The command
/// checks:
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class AddStepDefinitionToStepFlowDefinition
    : AppCommandBase<AddStepDefinitionToStepFlowDefinition, AddStepDefinitionToStepFlowDefinition.Request, AddStepDefinitionToStepFlowDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddStepDefinitionToStepFlowDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddStepDefinitionToStepFlowDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="stepFlowDefinitionNId">
        /// The natural key identifier of the Step Flow Definition that will be linked to the to-be-created
        /// Step Definition. Maximum length: 255
        /// </param>
        /// <param name="stepDefinitionNId">
        /// The natural key identifier of the to-be-created Step Definition. Maximum length: 255
        /// </param>
        /// <param name="stepTemplateNId">
        /// The natural key identifier of the Step Template used to create the new Step Definition. Maximum
        /// length: 255
        /// </param>
        public Request(string stepFlowDefinitionNId, string stepDefinitionNId, string stepTemplateNId)
        {
            ArgumentNullException.ThrowIfNull(stepFlowDefinitionNId);
            ArgumentNullException.ThrowIfNull(stepDefinitionNId);
            ArgumentNullException.ThrowIfNull(stepTemplateNId);

            StepFlowDefinitionNId = stepFlowDefinitionNId;
            StepDefinitionNId = stepDefinitionNId;
            StepTemplateNId = stepTemplateNId;
        }

        /// <summary>
        /// The natural key identifier of the Step Flow Definition that will be linked to the to-be-created
        /// Step Definition. Maximum length: 255
        /// </summary>
        public string StepFlowDefinitionNId { get; }

        /// <summary>
        /// The natural key identifier of the to-be-created Step Definition. Maximum length: 255
        /// </summary>
        public string StepDefinitionNId { get; }

        /// <summary>
        /// The natural key identifier of the Step Template used to create the new Step Definition. Maximum
        /// length: 255
        /// </summary>
        public string StepTemplateNId { get; }
    }

    /// <summary>
    /// The result returned by AddStepDefinitionToStepFlowDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique key identifier of the new Step Definition.
        /// </summary>
        public Guid? StepDefinitionId { get; init; }
    }
}
