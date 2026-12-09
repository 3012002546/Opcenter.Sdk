using Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PIOrder;

/// <summary>
/// The reading function that populates the Order Material Overview table. Fetches the Materials involved in
/// the execution of the Order and displays in the Material Overview tab of Order page in runtime user
/// interface.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class RF_GetOrderMaterialDetails
    : ReadingFunctionBase<RF_GetOrderMaterialDetails, RF_GetOrderMaterialDetails.Request, RF_GetOrderMaterialDetails.Response>
{
    private RF_GetOrderMaterialDetails()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetOrderMaterialDetails.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="orderNId">
        /// The natural identifier of the Order. Maximum length: 255
        /// </param>
        public Request(string orderNId)
        {
            ArgumentNullException.ThrowIfNull(orderNId);

            OrderNId = orderNId;
        }

        /// <summary>
        /// The natural identifier of the Order. Maximum length: 255
        /// </summary>
        public string OrderNId { get; }

        /// <summary>
        /// List of Requirement Tag values to filter the Material Requirement Tags of the Order Operation.
        /// </summary>
        public List<string>? MaterialTags { get; init; }

        /// <summary>
        /// Separator used to delimitate values inside property Requirement Tag of Order Operation Material
        /// Requirements to filter on. Maximum length: 1
        /// </summary>
        public string? TagSeparator { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetOrderMaterialDetails.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The name of Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The sequence number of the Order Operation Material Requirement.
        /// </summary>
        public decimal? Sequence { get; init; }

        /// <summary>
        /// The planned quantity of Material of the MTU, or of the Material Lot.
        /// </summary>
        public decimal? QuantityRequired { get; init; }

        /// <summary>
        /// The quantity of Material of the MTU, or of the Material Lot.
        /// </summary>
        public decimal? QuantityActual { get; init; }

        /// <summary>
        /// The natural identifier of the unit of measure used to express the quantity of Material. Maximum
        /// length: 255
        /// </summary>
        public string? UoM { get; init; }

        /// <summary>
        /// This field is used to indicate Materials related to each other. Maximum length: 255
        /// </summary>
        public string? RequirementTag { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The Tolerance percentage that can be applied on the Material.
        /// </summary>
        public decimal? Tolerance { get; init; }

        /// <summary>
        /// The current quantity of the Material.
        /// </summary>
        public decimal? CurrentQuantity { get; init; }

        /// <summary>
        /// The potency of the Material.
        /// </summary>
        public decimal? MaterialPotency { get; init; }

        /// <summary>
        /// The density of the Material.
        /// </summary>
        public decimal? MaterialDensity { get; init; }

        /// <summary>
        /// This field is used to identify related Actual Materials. Similar to the Requirement Tag of a
        /// Material Requirement Maximum length: 255
        /// </summary>
        public string? ActualTag { get; init; }

        /// <summary>
        /// Specifies how the Material will be used during the execution of a Order Operation. For example,
        /// the Material could represent either the contribution (INPUT) or the result (OUTPUT) of the Order
        /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
        /// Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// Classifies the Material depending on how it is used during the execution of a Order Operation, for
        /// example as consumed or produced. No predefined values are provided. Maximum length: 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// The revision of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The list of Actual MTUs assigned to Operation.
        /// </summary>
        public List<OrderOperationActualMaterialMTU>? LotsMTUs { get; init; }
    }
}
