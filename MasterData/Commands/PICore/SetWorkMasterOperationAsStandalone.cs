namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Removes the link between the Work Master Operation and the Operation starting from which the Work Master
/// Operation has been created. Before removing the link, the commands links the Work Master Operation to all
/// the Process Definition that are linked to the Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetWorkMasterOperationAsStandalone
    : AppCommandBase<SetWorkMasterOperationAsStandalone, SetWorkMasterOperationAsStandalone.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkMasterOperationAsStandalone(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkMasterOperationAsStandalone.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Master Operation.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Master Operation.
        /// </summary>
        public Guid Id { get; }
    }
}
