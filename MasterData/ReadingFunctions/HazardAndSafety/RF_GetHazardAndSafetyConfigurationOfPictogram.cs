namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Returns assignable or already assigned HazardAndSafetyConfigurations for the selected
/// HazardAndSafetyPictogram.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetHazardAndSafetyConfigurationOfPictogram
    : ReadingFunctionBase<RF_GetHazardAndSafetyConfigurationOfPictogram, RF_GetHazardAndSafetyConfigurationOfPictogram.Request, RF_GetHazardAndSafetyConfigurationOfPictogram.Response>
{
    private RF_GetHazardAndSafetyConfigurationOfPictogram()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetHazardAndSafetyConfigurationOfPictogram.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pictogramId">
        /// The primary key identifier of the selected HazardAndSafetyPictogram.
        /// </param>
        /// <param name="associatedToPictogram">
        /// Checks whether to return associated or unassociated HazardAndSafetyConfigurations.
        /// </param>
        public Request(Guid pictogramId, bool associatedToPictogram)
        {
            PictogramId = pictogramId;
            AssociatedToPictogram = associatedToPictogram;
        }

        /// <summary>
        /// The primary key identifier of the selected HazardAndSafetyPictogram.
        /// </summary>
        public Guid PictogramId { get; }

        /// <summary>
        /// Checks whether to return associated or unassociated HazardAndSafetyConfigurations.
        /// </summary>
        public bool AssociatedToPictogram { get; }
    }

    /// <summary>
    /// One record returned by RF_GetHazardAndSafetyConfigurationOfPictogram.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural key identifier of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The revision of the HazardAndSafetyConfiguration. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// The primary key identifier of the HazardAndSafetyConfiguration.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The date when the HazardAndSafetyConfiguration was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date when the HazardAndSafetyConfiguration was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }
    }
}
