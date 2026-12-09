namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Associates a Hazard And Safety Statement to a Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class AssociateHazardAndSafetyStatementToHazardAndSafetyConfiguration
    : AppCommandBase<AssociateHazardAndSafetyStatementToHazardAndSafetyConfiguration, AssociateHazardAndSafetyStatementToHazardAndSafetyConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateHazardAndSafetyStatementToHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateHazardAndSafetyStatementToHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="statementId">
        /// The primary key identifier of the Hazard And Safety Statement that will be associated to the
        /// Hazard And Safety Configuration.
        /// </param>
        /// <param name="configurationId">
        /// The primary key identifier of the HazardAndSafetyConfiguration the HazardAndSafetyStatement will
        /// be associated to.
        /// </param>
        /// <param name="sequence">
        /// This value denotes the order in which the Statements Of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </param>
        public Request(Guid statementId, Guid configurationId, int sequence)
        {
            StatementId = statementId;
            ConfigurationId = configurationId;
            Sequence = sequence;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Statement that will be associated to the
        /// Hazard And Safety Configuration.
        /// </summary>
        public Guid StatementId { get; }

        /// <summary>
        /// The primary key identifier of the HazardAndSafetyConfiguration the HazardAndSafetyStatement will
        /// be associated to.
        /// </summary>
        public Guid ConfigurationId { get; }

        /// <summary>
        /// This value denotes the order in which the Statements Of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </summary>
        public int Sequence { get; }
    }
}
