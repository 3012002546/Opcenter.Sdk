namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Takes part of the source Material Tracking Unit quantity (source quantity) to create a new MTU, which
/// inherits Material, Material Lot, State Machine and Properties from the source. If an MTU Template is
/// specified as input, the new MTU inherits its state machine and properties. If no quantity is specified as
/// input (SplitQuantity.QuantityValue =0 or SplitQuantity.QuantityValue = NULL), the entire source Material
/// Tracking Unit quantity is taken, setting the source MTU quantity to zero. The quantity that must be taken
/// must be expressed with the same Unit of Measure of the source quantity. It is possible to use a different
/// Unit of Measure only if it belongs to the same dimension. The command:
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_SplitMTU
    : AppCommandBase<PIMaterial_SplitMTU, PIMaterial_SplitMTU.Request, PIMaterial_SplitMTU.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_SplitMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_SplitMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the MTU to be split. Maximum length: 255
        /// </param>
        /// <param name="splitQuantity">
        /// The quantity that must be taken from the source MTU.
        /// </param>
        public Request(
            string nId,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType splitQuantity)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(splitQuantity);

            NId = nId;
            SplitQuantity = splitQuantity;
        }

        /// <summary>
        /// The natural identifier of the MTU to be split. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The quantity that must be taken from the source MTU.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType SplitQuantity { get; }

        /// <summary>
        /// The natural key identifier of a Template that will be used for the creation of the new MTU.
        /// Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// A set of optional properties used to define the operation context.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }
    }

    /// <summary>
    /// The result returned by PIMaterial_SplitMTU.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique key identifier of the new MTU.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
