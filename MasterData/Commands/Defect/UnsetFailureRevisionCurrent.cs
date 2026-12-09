namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Unsets a Failure Revision as Current.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UnsetFailureRevisionCurrent
    : AppCommandBase<UnsetFailureRevisionCurrent, UnsetFailureRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetFailureRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetFailureRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Failure to unset as current
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Failure to unset as current
        /// </summary>
        public Guid Id { get; }
    }
}
