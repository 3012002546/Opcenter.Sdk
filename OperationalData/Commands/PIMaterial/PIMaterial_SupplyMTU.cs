namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Adds a quantity of material to a Material Tracking Unit. The quantity that is going to be added must be
/// expressed with the same Unit of Measure as the Material Tracking Unit quantity. You can use a different
/// Unit of Measure only if it belongs to the same dimension. The command:
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_SupplyMTU
    : AppCommandBase<PIMaterial_SupplyMTU, PIMaterial_SupplyMTU.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_SupplyMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_SupplyMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// - Maximum length: 255
        /// </param>
        /// <param name="supplyQuantity">
        /// -
        /// </param>
        /// <param name="customFields">
        /// -
        /// </param>
        public Request(
            string nId,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType supplyQuantity,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> customFields)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(supplyQuantity);
            ArgumentNullException.ThrowIfNull(customFields);

            NId = nId;
            SupplyQuantity = supplyQuantity;
            CustomFields = customFields;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType SupplyQuantity { get; }

        /// <summary>
        /// -
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> CustomFields { get; }
    }
}
