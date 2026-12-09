namespace Opcenter.Sdk.OperationalData.Commands.StepFlow;

/// <summary>
/// Creates a new Step Flow. The command generates a natural identifier based on the configured numbering
/// pattern in case no Step Flow NId is given. The command checks if the given Step Flow NId already exists,
/// if so, error -12400 is returned. The command checks if the given Step Flow Definition NId exists, if so,
/// error -12401 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class CreateStepFlowFromStepFlowDefinition
    : AppCommandBase<CreateStepFlowFromStepFlowDefinition, CreateStepFlowFromStepFlowDefinition.Request, CreateStepFlowFromStepFlowDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateStepFlowFromStepFlowDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateStepFlowFromStepFlowDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="stepFlowDefinitionNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string stepFlowDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(stepFlowDefinitionNId);

            StepFlowDefinitionNId = stepFlowDefinitionNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string StepFlowDefinitionNId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? StepFlowNId { get; init; }
    }

    /// <summary>
    /// The result returned by CreateStepFlowFromStepFlowDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? StepFlowId { get; init; }
    }
}
