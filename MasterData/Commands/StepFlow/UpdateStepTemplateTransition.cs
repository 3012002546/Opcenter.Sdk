namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Updates the selected Step Template Transition. The command checks if the given Id exists, if not error
/// -12300 is raised.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class UpdateStepTemplateTransition
    : AppCommandBase<UpdateStepTemplateTransition, UpdateStepTemplateTransition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStepTemplateTransition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStepTemplateTransition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Template Transition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Template Transition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Step Template Transition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the Step Template Transition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
