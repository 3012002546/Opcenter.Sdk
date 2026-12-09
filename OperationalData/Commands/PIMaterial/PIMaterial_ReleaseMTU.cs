namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Creates an MTU as derived from a specific Lot.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_ReleaseMTU
    : AppCommandBase<PIMaterial_ReleaseMTU, PIMaterial_ReleaseMTU.Request, PIMaterial_ReleaseMTU.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_ReleaseMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_ReleaseMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUNId">
        /// The natural identifier of the MTU to be released. Maximum length: 255
        /// </param>
        /// <param name="lotId">
        /// The identifier of the Material Lot.
        /// </param>
        /// <param name="quantity">
        /// The quantity of Material contained in the MTU.
        /// </param>
        public Request(string mTUNId, Guid lotId, decimal quantity)
        {
            ArgumentNullException.ThrowIfNull(mTUNId);

            MTUNId = mTUNId;
            LotId = lotId;
            Quantity = quantity;
        }

        /// <summary>
        /// The natural identifier of the MTU to be released. Maximum length: 255
        /// </summary>
        public string MTUNId { get; }

        /// <summary>
        /// The identifier of the Material Lot.
        /// </summary>
        public Guid LotId { get; }

        /// <summary>
        /// The quantity of Material contained in the MTU.
        /// </summary>
        public decimal Quantity { get; }

        /// <summary>
        /// Time (in UTC) when the operation occurs.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment where the MTU is created. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The name of the MTU. Maximum length: 255.
        /// </summary>
        public string? MTUName { get; init; }

        /// <summary>
        /// Additional information on the MTU. Maximum length: 512.
        /// </summary>
        public string? MTUDescription { get; init; }

        /// <summary>
        /// The natural identifier of the MTU template used to create the MTU. Maximum length: 255
        /// </summary>
        public string? MTUTemplateNId { get; init; }
    }

    /// <summary>
    /// The result returned by PIMaterial_ReleaseMTU.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the MTU that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
