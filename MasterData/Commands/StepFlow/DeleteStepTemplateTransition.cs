namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Deletes the given Step Template Transition. The command checks if the given Step Transition Id exists, if
/// not error -12300 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class DeleteStepTemplateTransition
    : AppCommandBase<DeleteStepTemplateTransition, DeleteStepTemplateTransition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteStepTemplateTransition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteStepTemplateTransition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Template Transition to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Template Transition to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
