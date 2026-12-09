using Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Calls the RF_GetPictogramsAndStatementsOfConfiguration Reading Function in the HazardAndSafety App.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetPictogramsAndStatementsOfConfiguration
    : ReadingFunctionBase<RF_GetPictogramsAndStatementsOfConfiguration, RF_GetPictogramsAndStatementsOfConfiguration.Request, RF_GetPictogramsAndStatementsOfConfiguration.Response>
{
    private RF_GetPictogramsAndStatementsOfConfiguration()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetPictogramsAndStatementsOfConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="configurationId">
        /// -
        /// </param>
        public Request(Guid configurationId)
        {
            ConfigurationId = configurationId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid ConfigurationId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetPictogramsAndStatementsOfConfiguration.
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
        /// - Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? SourceRevision { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<PictogramParameterType>? Pictograms { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<StatementParameterType>? Statements { get; init; }
    }
}
