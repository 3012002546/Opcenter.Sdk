namespace Opcenter.Sdk.MasterData.Commands.EquipmentHistorian;

/// <summary>
/// Add Historian related configuration to Equipment Configration. For future use.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentHistorian)]
public sealed class EquipmentHistorian_UpdateHistorianExtFacet
    : AppCommandBase<EquipmentHistorian_UpdateHistorianExtFacet, EquipmentHistorian_UpdateHistorianExtFacet.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentHistorian_UpdateHistorianExtFacet(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentHistorian_UpdateHistorianExtFacet.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="historianRelevant">
        /// True if the Equipment Configuration must be synchronized with Historian. For future use.
        /// </param>
        /// <param name="equipmentConfigurationId">
        /// ID of Equipment Configuration.
        /// </param>
        public Request(bool historianRelevant, Guid equipmentConfigurationId)
        {
            HistorianRelevant = historianRelevant;
            EquipmentConfigurationId = equipmentConfigurationId;
        }

        /// <summary>
        /// ID necessary by Historian to identify the equipment. For future use. Maximum length: 255
        /// </summary>
        public string? HistorianId { get; init; }

        /// <summary>
        /// True if the Equipment Configuration must be synchronized with Historian. For future use.
        /// </summary>
        public bool HistorianRelevant { get; }

        /// <summary>
        /// ID of Equipment Configuration.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }
    }
}
