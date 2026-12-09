namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Deletes one or more Order User Fields. Verifies that Orders are not frozen. If more than one Orders are
/// frozen, the error 11219 is raised.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class DeleteOrderUserFields
    : AppCommandBase<DeleteOrderUserFields, DeleteOrderUserFields.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteOrderUserFields(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteOrderUserFields.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The list of primary key identifiers of the Order User Fields to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The list of primary key identifiers of the Order User Fields to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }
}
