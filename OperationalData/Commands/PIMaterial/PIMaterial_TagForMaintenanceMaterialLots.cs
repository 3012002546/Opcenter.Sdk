namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// This Command starts the maintenance process of a list of Material Lots. It does not perform anything by
/// itself but it triggers Post-Actions that are responsible for the maintenance actions on the provided
/// Material Lots: such as cleaning Entities related to the given Material Lots.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_TagForMaintenanceMaterialLots
    : AppCommandBase<PIMaterial_TagForMaintenanceMaterialLots, PIMaterial_TagForMaintenanceMaterialLots.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_TagForMaintenanceMaterialLots(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_TagForMaintenanceMaterialLots.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The list of primary key identifiers of the Material Lots.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The list of primary key identifiers of the Material Lots.
        /// </summary>
        public List<Guid> Ids { get; }
    }
}
