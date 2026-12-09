namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Deletes the selected Step Flow Definition. The command checks if the given Step Flow Definition Id exists,
/// if not error -12300 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class DeleteStepFlowDefinition
    : AppCommandBase<DeleteStepFlowDefinition, DeleteStepFlowDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteStepFlowDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteStepFlowDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Flow Definition to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Flow Definition to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
