namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Deletes an operation parameter specification of a Work Master.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteOperationParameterSpecification
    : AppCommandBase<DeleteOperationParameterSpecification, DeleteOperationParameterSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteOperationParameterSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteOperationParameterSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The identifier of the operation parameter specification to be deleted from the Work Master.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The identifier of the operation parameter specification to be deleted from the Work Master.
        /// </summary>
        public List<Guid> Ids { get; }
    }
}
