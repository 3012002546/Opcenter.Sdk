namespace Opcenter.Sdk.MasterData.ReadingFunctions.DefectMaterial;

/// <summary>
/// Retrives the Materials associated with Failure.
/// </summary>
[OpcenterApp(OpcenterApps.DefectMaterial)]
public sealed class DefectMaterial_GetMaterialsLinkToFailure
    : ReadingFunctionBase<DefectMaterial_GetMaterialsLinkToFailure, DefectMaterial_GetMaterialsLinkToFailure.Request, DefectMaterial_GetMaterialsLinkToFailure.Response>
{
    private DefectMaterial_GetMaterialsLinkToFailure()
    {
    }

    /// <summary>
    /// Input parameters for DefectMaterial_GetMaterialsLinkToFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureId">
        /// Primary key identifier of the Failure.
        /// </param>
        public Request(Guid failureId)
        {
            FailureId = failureId;
        }

        /// <summary>
        /// Primary key identifier of the Failure.
        /// </summary>
        public Guid FailureId { get; }
    }

    /// <summary>
    /// One record returned by DefectMaterial_GetMaterialsLinkToFailure.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Natural key identifier of the Material. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// Name of the Material. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Material. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
