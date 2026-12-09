namespace Opcenter.Sdk.MasterData.Commands.DefectMaterial;

/// <summary>
/// Associates the Materials to the Failure.
/// </summary>
[OpcenterApp(OpcenterApps.DefectMaterial)]
public sealed class DefectMaterial_AssociateMaterialsToFailure
    : AppCommandBase<DefectMaterial_AssociateMaterialsToFailure, DefectMaterial_AssociateMaterialsToFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DefectMaterial_AssociateMaterialsToFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DefectMaterial_AssociateMaterialsToFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNIds">
        /// List of natural key identifiers of the Materials to associate to the Failure.
        /// </param>
        /// <param name="failureId">
        /// Primary key identifier of the Failure.
        /// </param>
        public Request(List<string> materialNIds, Guid failureId)
        {
            ArgumentNullException.ThrowIfNull(materialNIds);

            MaterialNIds = materialNIds;
            FailureId = failureId;
        }

        /// <summary>
        /// List of natural key identifiers of the Materials to associate to the Failure.
        /// </summary>
        public List<string> MaterialNIds { get; }

        /// <summary>
        /// Primary key identifier of the Failure.
        /// </summary>
        public Guid FailureId { get; }
    }
}
