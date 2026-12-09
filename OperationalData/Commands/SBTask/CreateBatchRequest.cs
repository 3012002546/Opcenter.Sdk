namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Fires the CreateBatchEvent.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class CreateBatchRequest
    : AppCommandBase<CreateBatchRequest, CreateBatchRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBatchRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBatchRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="createBatchArgs">
        /// The data required by the control system in order to create a batch.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell where the batch has to be created. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.CreateBatchArgs createBatchArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(createBatchArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.createBatchArgs = createBatchArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to create a batch.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.CreateBatchArgs createBatchArgs { get; }

        /// <summary>
        /// The name of the process cell where the batch has to be created. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
