namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Removes the setting as Current from an Operation revision.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UnsetOperationRevisionCurrent
    : AppCommandBase<UnsetOperationRevisionCurrent, UnsetOperationRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetOperationRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetOperationRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation.
        /// </summary>
        public Guid Id { get; }
    }
}
