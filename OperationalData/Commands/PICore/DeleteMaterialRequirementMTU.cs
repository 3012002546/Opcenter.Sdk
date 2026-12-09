namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Removes the association previously set between a list of MTUs and a Work Order Operation Material
/// Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteMaterialRequirementMTU
    : AppCommandBase<DeleteMaterialRequirementMTU, DeleteMaterialRequirementMTU.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialRequirementMTU(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialRequirementMTU.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The identifiers of the MTUs for which the association with the Work Order Operation Material
        /// Requirement must be removed.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The identifiers of the MTUs for which the association with the Work Order Operation Material
        /// Requirement must be removed.
        /// </summary>
        public List<Guid> Ids { get; }
    }
}
