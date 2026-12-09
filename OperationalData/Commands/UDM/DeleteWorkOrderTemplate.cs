namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Deletes an existing Work Order Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class DeleteWorkOrderTemplate
    : AppCommandBase<DeleteWorkOrderTemplate, DeleteWorkOrderTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkOrderTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkOrderTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Template to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Template to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
