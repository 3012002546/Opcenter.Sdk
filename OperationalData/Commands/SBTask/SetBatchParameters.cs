namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Updates one or more runtime batch parameters.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class SetBatchParameters
    : AppCommandBase<SetBatchParameters, SetBatchParameters.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBatchParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBatchParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="setBatchParametersArgs">
        /// The data required by the control system in order to change one or more runtime batch parameters.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell where the command must be performed. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.SetBatchParametersArgs setBatchParametersArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(setBatchParametersArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.setBatchParametersArgs = setBatchParametersArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// The data required by the control system in order to change one or more runtime batch parameters.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.SetBatchParametersArgs setBatchParametersArgs { get; }

        /// <summary>
        /// The name of the process cell where the command must be performed. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
