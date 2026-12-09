using Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Same as RF_GetPictogramsAndStatementsOfConfiguration but can be called with NId and Revision.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev
    : ReadingFunctionBase<RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev, RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev.Request, RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev.Response>
{
    private RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="configurationNId">
        /// - Maximum length: 255
        /// </param>
        /// <param name="configurationRevision">
        /// - Maximum length: 255
        /// </param>
        public Request(string configurationNId, string configurationRevision)
        {
            ArgumentNullException.ThrowIfNull(configurationNId);
            ArgumentNullException.ThrowIfNull(configurationRevision);

            ConfigurationNId = configurationNId;
            ConfigurationRevision = configurationRevision;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string ConfigurationNId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string ConfigurationRevision { get; }
    }

    /// <summary>
    /// One record returned by RF_GetPictogramsAndStatementsOfConfigurationByNIdAndRev.
    /// </summary>
    public sealed class Response
    {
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
