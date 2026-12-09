namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Creates a new Step Flow Definition. The command checks if the given Step Flow Definition NId already
/// exists, if so error -12301 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class CreateStepFlowDefinition
    : AppCommandBase<CreateStepFlowDefinition, CreateStepFlowDefinition.Request, CreateStepFlowDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateStepFlowDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateStepFlowDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the to-be-created Step Flow Definition. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the to-be-created Step Flow Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the to-be-created Step Flow Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the to-be-created Step Flow Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The type of the to-be-created Step Flow Definition. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }
    }

    /// <summary>
    /// The result returned by CreateStepFlowDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique key identifier of the new Step Flow Definition.
        /// </summary>
        public Guid? StepFlowDefinitionId { get; init; }
    }
}
