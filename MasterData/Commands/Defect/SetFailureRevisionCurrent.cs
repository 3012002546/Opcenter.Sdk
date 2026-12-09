namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Sets a Failure Revision to Current.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class SetFailureRevisionCurrent
    : AppCommandBase<SetFailureRevisionCurrent, SetFailureRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetFailureRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetFailureRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Failure to set as current
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Failure to set as current
        /// </summary>
        public Guid Id { get; }
    }
}
