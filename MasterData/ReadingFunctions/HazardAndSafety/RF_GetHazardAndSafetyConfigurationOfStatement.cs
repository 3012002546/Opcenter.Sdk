namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Returns assignable or already assigned HazardAndSafetyConfigurations for the selected
/// HazardAndSafetyStatement.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetHazardAndSafetyConfigurationOfStatement
    : ReadingFunctionBase<RF_GetHazardAndSafetyConfigurationOfStatement, RF_GetHazardAndSafetyConfigurationOfStatement.Request, RF_GetHazardAndSafetyConfigurationOfStatement.Response>
{
    private RF_GetHazardAndSafetyConfigurationOfStatement()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetHazardAndSafetyConfigurationOfStatement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="statementId">
        /// The primary key identifier of the selected HazardAndSafetyStatement.
        /// </param>
        /// <param name="associatedToStatement">
        /// Checks whether to return associated or unassociated HazardAndSafetyConfigurations.
        /// </param>
        public Request(Guid statementId, bool associatedToStatement)
        {
            StatementId = statementId;
            AssociatedToStatement = associatedToStatement;
        }

        /// <summary>
        /// The primary key identifier of the selected HazardAndSafetyStatement.
        /// </summary>
        public Guid StatementId { get; }

        /// <summary>
        /// Checks whether to return associated or unassociated HazardAndSafetyConfigurations.
        /// </summary>
        public bool AssociatedToStatement { get; }
    }

    /// <summary>
    /// One record returned by RF_GetHazardAndSafetyConfigurationOfStatement.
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
