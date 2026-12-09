namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Declares a list of MTUs that will be logically grouped in a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_DeclareMTU
    : AppCommandBase<PIMaterial_DeclareMTU, PIMaterial_DeclareMTU.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_DeclareMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_DeclareMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUIds">
        /// The list of the identifiers of the MTUs that must be grouped in a Material Lot.
        /// </param>
        /// <param name="lotNId">
        /// The natural identifier of the Material Lot. Maximum length: 255
        /// </param>
        public Request(List<Guid> mTUIds, string lotNId)
        {
            ArgumentNullException.ThrowIfNull(mTUIds);
            ArgumentNullException.ThrowIfNull(lotNId);

            MTUIds = mTUIds;
            LotNId = lotNId;
        }

        /// <summary>
        /// The list of the identifiers of the MTUs that must be grouped in a Material Lot.
        /// </summary>
        public List<Guid> MTUIds { get; }

        /// <summary>
        /// The natural identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string LotNId { get; }

        /// <summary>
        /// Time (in UTC) when the operation is performed.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }
    }
}
