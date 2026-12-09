namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Calls the RF_GetPictogramById Reading Function in the HazardAndSafety App.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetPictogramById
    : ReadingFunctionBase<RF_GetPictogramById, RF_GetPictogramById.Request, RF_GetPictogramById.Response>
{
    private RF_GetPictogramById()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetPictogramById.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pictogramId">
        /// -
        /// </param>
        public Request(Guid pictogramId)
        {
            PictogramId = pictogramId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid PictogramId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetPictogramById.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// - Maximum length: 1048576
        /// </summary>
        public byte[]? Icon { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.PictogramTypes? Type { get; init; }
    }
}
