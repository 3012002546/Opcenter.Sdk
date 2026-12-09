namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Calculates the quantity of Material not already assigned to be produced by the Work Order.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_CalculateUnplannedQuantityForOrder
    : ReadingFunctionBase<RF_CalculateUnplannedQuantityForOrder, RF_CalculateUnplannedQuantityForOrder.Request, RF_CalculateUnplannedQuantityForOrder.Response>
{
    private RF_CalculateUnplannedQuantityForOrder()
    {
    }

    /// <summary>
    /// Input parameters for RF_CalculateUnplannedQuantityForOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderNId">
        /// The natural key identifier of the Order. Maximum length: 255
        /// </param>
        public Request(string orderNId)
        {
            ArgumentNullException.ThrowIfNull(orderNId);

            OrderNId = orderNId;
        }

        /// <summary>
        /// The natural key identifier of the Order. Maximum length: 255
        /// </summary>
        public string OrderNId { get; }
    }

    /// <summary>
    /// One record returned by RF_CalculateUnplannedQuantityForOrder.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The quantity of Material not already assigned to be produced by the Work Order.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? UnplannedQuantity { get; init; }
    }
}
