namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Updates an existing Statement of Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class UpdateStatementOfConfiguration
    : AppCommandBase<UpdateStatementOfConfiguration, UpdateStatementOfConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStatementOfConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStatementOfConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="statementId">
        /// The primary key identifier of the Hazard And Safety Statement that is associated to the Hazard And
        /// Safety Configuration.
        /// </param>
        /// <param name="sequence">
        /// This value denotes the order in which the Statements of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </param>
        /// <param name="configurationId">
        /// The primary key identifier of the Hazard And Safety Configuration to which the Hazard And Safety
        /// Statement is associated.
        /// </param>
        public Request(Guid statementId, int sequence, Guid configurationId)
        {
            StatementId = statementId;
            Sequence = sequence;
            ConfigurationId = configurationId;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Statement that is associated to the Hazard And
        /// Safety Configuration.
        /// </summary>
        public Guid StatementId { get; }

        /// <summary>
        /// This value denotes the order in which the Statements of Configuration are displayed when the
        /// related Hazard And Safety Configuration is displayed on the user interface.
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Configuration to which the Hazard And Safety
        /// Statement is associated.
        /// </summary>
        public Guid ConfigurationId { get; }
    }
}
