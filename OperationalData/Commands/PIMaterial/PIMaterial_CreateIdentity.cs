namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Assigns a specific Material to a specific MTU according to the Unit of Measure. If the MTU Quantity
/// Property is not set, it is mandatory to: set the Quantity input, if the UoM of the Material, identified by
/// MaterialNId, is defined,otherwise set also the UoM input.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateIdentity
    : AppCommandBase<PIMaterial_CreateIdentity, PIMaterial_CreateIdentity.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateIdentity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateIdentity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUId">
        /// The identifier of the MTU the Material is assigned to.
        /// </param>
        /// <param name="materialNId">
        /// The natural identifier of the Material to be assigned to the MTU. Maximum length: 255
        /// </param>
        public Request(Guid mTUId, string materialNId)
        {
            ArgumentNullException.ThrowIfNull(materialNId);

            MTUId = mTUId;
            MaterialNId = materialNId;
        }

        /// <summary>
        /// The identifier of the MTU the Material is assigned to.
        /// </summary>
        public Guid MTUId { get; }

        /// <summary>
        /// The natural identifier of the Material to be assigned to the MTU. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The natural identifier of the Unit of Measure used to express the Material quantity. Maximum
        /// length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// Time (in UTC) when the operation has been performed.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The revision of the Material. If this field is empty, the current revision of the Material is
        /// used. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material to be assigned to the MTU.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot to be assigned to the MTU. Maximum length: 255
        /// </summary>
        public string? LotNId { get; init; }
    }
}
