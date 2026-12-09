namespace Opcenter.Sdk.MasterData.Commands.DefectMaterial;

/// <summary>
/// Disassociates the Materials from the Failure.
/// </summary>
[OpcenterApp(OpcenterApps.DefectMaterial)]
public sealed class DefectMaterial_DisassociateMaterialsFromFailure
    : AppCommandBase<DefectMaterial_DisassociateMaterialsFromFailure, DefectMaterial_DisassociateMaterialsFromFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DefectMaterial_DisassociateMaterialsFromFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DefectMaterial_DisassociateMaterialsFromFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureId">
        /// Primary key identifier of the Failure.
        /// </param>
        /// <param name="materialNIds">
        /// List of natural key identifiers of the Materials to disassociate to the Failure.
        /// </param>
        public Request(Guid failureId, List<string> materialNIds)
        {
            ArgumentNullException.ThrowIfNull(materialNIds);

            FailureId = failureId;
            MaterialNIds = materialNIds;
        }

        /// <summary>
        /// Primary key identifier of the Failure.
        /// </summary>
        public Guid FailureId { get; }

        /// <summary>
        /// List of natural key identifiers of the Materials to disassociate to the Failure.
        /// </summary>
        public List<string> MaterialNIds { get; }
    }
}
