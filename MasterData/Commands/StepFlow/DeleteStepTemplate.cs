namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Deletes the given Step Template. The command checks if the given Step Template Id exists, if not error
/// -12300 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class DeleteStepTemplate
    : AppCommandBase<DeleteStepTemplate, DeleteStepTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteStepTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteStepTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// -
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid Id { get; }
    }
}
