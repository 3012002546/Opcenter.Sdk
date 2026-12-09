namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Recovers all Work Process in pending status
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class RecoverWorkProcesses
    : AppCommandBase<RecoverWorkProcesses, RecoverWorkProcesses.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RecoverWorkProcesses(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RecoverWorkProcesses.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Id input field.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The Opcenter ChainId input field.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
