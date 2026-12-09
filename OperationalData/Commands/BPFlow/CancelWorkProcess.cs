namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// It cancels the selected Work Process
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CancelWorkProcess
    : AppCommandBase<CancelWorkProcess, CancelWorkProcess.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CancelWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CancelWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Process to be canceled
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Process to be canceled
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
