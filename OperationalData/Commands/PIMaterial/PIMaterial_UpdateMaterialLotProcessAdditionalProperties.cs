namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Updates the process-related Facet to the given MaterialLot Entity. If the respective Facet does not exist,
/// this command creates it for the Material Lot. This command checks the MaterialLot
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_UpdateMaterialLotProcessAdditionalProperties
    : AppCommandBase<PIMaterial_UpdateMaterialLotProcessAdditionalProperties, PIMaterial_UpdateMaterialLotProcessAdditionalProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_UpdateMaterialLotProcessAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_UpdateMaterialLotProcessAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Density of the Material of the Material Lot.
        /// </summary>
        public decimal? Density { get; init; }

        /// <summary>
        /// The Potency of the Material of the Material Lot.
        /// </summary>
        public decimal? Potency { get; init; }

        /// <summary>
        /// This is the date at which the Material Lot expires.
        /// </summary>
        public DateTimeOffset? ExpiryDate { get; init; }

        /// <summary>
        /// This is the date after which the Material Lot must no be used anymore.
        /// </summary>
        public DateTimeOffset? LDU { get; init; }
    }
}
