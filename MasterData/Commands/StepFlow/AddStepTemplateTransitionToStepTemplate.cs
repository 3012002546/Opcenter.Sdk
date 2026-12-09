namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Creates a new Step Template Transition and adds it to the given Step Template. The command checks:
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class AddStepTemplateTransitionToStepTemplate
    : AppCommandBase<AddStepTemplateTransitionToStepTemplate, AddStepTemplateTransitionToStepTemplate.Request, AddStepTemplateTransitionToStepTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddStepTemplateTransitionToStepTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddStepTemplateTransitionToStepTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parentStepTemplateNId">
        /// The natural key identifier of the parent Step Template. Maximum length: 255
        /// </param>
        /// <param name="nId">
        /// The natural key identifier of the to-be-created Step Template Transition. Maximum length: 255
        /// </param>
        public Request(string parentStepTemplateNId, string nId)
        {
            ArgumentNullException.ThrowIfNull(parentStepTemplateNId);
            ArgumentNullException.ThrowIfNull(nId);

            ParentStepTemplateNId = parentStepTemplateNId;
            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the parent Step Template. Maximum length: 255
        /// </summary>
        public string ParentStepTemplateNId { get; }

        /// <summary>
        /// The natural key identifier of the to-be-created Step Template Transition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the to-be-created Step Template Transition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the to-be-created Step Template Transition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by AddStepTemplateTransitionToStepTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique key identifier of the Step Template Transition.
        /// </summary>
        public Guid? StepTemplateTransitionId { get; init; }
    }
}
