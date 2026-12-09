namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Returns assignable or already assigned HazardAndSafetyStatements for the selected configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetStatementsOfConfiguration
    : ReadingFunctionBase<RF_GetStatementsOfConfiguration, RF_GetStatementsOfConfiguration.Request, RF_GetStatementsOfConfiguration.Response>
{
    private RF_GetStatementsOfConfiguration()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetStatementsOfConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="configurationId">
        /// The primary key identifier of the selected HazardAndSafetyConfiguration.
        /// </param>
        /// <param name="associatedToConfiguration">
        /// Checks whether to return associated or unassociated HazardAndSafetyPictograms.
        /// </param>
        public Request(Guid configurationId, bool associatedToConfiguration)
        {
            ConfigurationId = configurationId;
            AssociatedToConfiguration = associatedToConfiguration;
        }

        /// <summary>
        /// The primary key identifier of the selected HazardAndSafetyConfiguration.
        /// </summary>
        public Guid ConfigurationId { get; }

        /// <summary>
        /// Checks whether to return associated or unassociated HazardAndSafetyPictograms.
        /// </summary>
        public bool AssociatedToConfiguration { get; }
    }

    /// <summary>
    /// One record returned by RF_GetStatementsOfConfiguration.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural key identifier of the HazardAndSafetyStatement. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the HazardAndSafetyStatement. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the HazardAndSafetyStatement. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the HazardAndSafetyStatement.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The sequence of the HazardAndSafetyStatement.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The date when the HazardAndSafetyStatement was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date when the HazardAndSafetyStatement was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }
    }
}
