namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Deletes an existing Work Order Data Template User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class DeleteWorkOrderTemplateUserField
    : AppCommandBase<DeleteWorkOrderTemplateUserField, DeleteWorkOrderTemplateUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkOrderTemplateUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkOrderTemplateUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Template User Field to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Template User Field to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
