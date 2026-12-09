namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// A part of the source Material Tracking Unit quantity is detached in order to be consumed in the production
/// process. If the input quantity is not specified (ConsumeQuantity.QuantityValue = 0 or
/// ConsumeQuantity.QuantityValue = NULL), the entire source Material Tracking Unit quantity is taken, setting
/// the source MTU quantity to zero. The quantity that is going to be decreased must be expressed with the
/// same Unit of Measure as the Material Tracking Unit quantity. You can use a different Unit of Measure only
/// if it belongs to the same dimension. The command: *Decreases the source Material Tracking Unit quantity by
/// the given input quantity. *Converts the UoM of the input quantity if different from MTU UoM, but belonging
/// to the same dimension. *When completing, the command rises the event MTUOperationCompleted with the info
/// about the quantity that has been decreased and the info about source MTU. The command may return the
/// following error codes, if some checks on input parameters fail: *Error -12100: the MTU, identified by NId,
/// does not exist. *Error -12101: no quantity is specified for source MTU (NULL or zero). *Error -12102: the
/// Unit of Measure used to express the ConsumeQuantity.QuantityValue is not compatible with that of source
/// quantity. *Error -12103: the specified input quantity exceeds the source MTU quantity. The command may
/// return the following error codes, during its execution: *Error -12105: a failure is occurred when
/// decreasing the source Material Tracking Unit quantity.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_ConsumeMTU
    : AppCommandBase<PIMaterial_ConsumeMTU, PIMaterial_ConsumeMTU.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_ConsumeMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_ConsumeMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the MTU to be consumed. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the MTU to be consumed. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? ConsumeQuantity { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }
    }
}
