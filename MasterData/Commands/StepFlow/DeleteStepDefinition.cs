namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Deletes the given Step Definition. The command checks if the given Step Definition Id exists, if not error
/// -12300 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class DeleteStepDefinition
    : AppCommandBase<DeleteStepDefinition, DeleteStepDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteStepDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteStepDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Definition to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Definition to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
