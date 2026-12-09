using Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// This command is automatically called when a Batch is updated by the automation system. The command does
/// not perform any business logic: it is meant to be implemented through the usage of post actions, or
/// attaching an handler to the OnBatchUpdate event, which is fired by the command on commit.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class BatchUpdate
    : AppCommandBase<BatchUpdate, BatchUpdate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BatchUpdate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BatchUpdate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="onBatchUpdateEventArgs">
        /// The details of the Batch which has been updated by the automation system.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts.OnBatchUpdateEventArgs onBatchUpdateEventArgs)
        {
            ArgumentNullException.ThrowIfNull(onBatchUpdateEventArgs);

            OnBatchUpdateEventArgs = onBatchUpdateEventArgs;
        }

        /// <summary>
        /// The details of the Batch which has been updated by the automation system.
        /// </summary>
        public OnBatchUpdateEventArgs OnBatchUpdateEventArgs { get; }
    }
}
