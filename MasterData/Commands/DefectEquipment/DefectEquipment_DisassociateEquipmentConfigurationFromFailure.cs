namespace Opcenter.Sdk.MasterData.Commands.DefectEquipment;

/// <summary>
/// Disassociates the Equipment from Failure.
/// </summary>
[OpcenterApp(OpcenterApps.DefectEquipment)]
public sealed class DefectEquipment_DisassociateEquipmentConfigurationFromFailure
    : AppCommandBase<DefectEquipment_DisassociateEquipmentConfigurationFromFailure, DefectEquipment_DisassociateEquipmentConfigurationFromFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DefectEquipment_DisassociateEquipmentConfigurationFromFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DefectEquipment_DisassociateEquipmentConfigurationFromFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationNIds">
        /// The list of natural key identifiers of the Equipment Configuration.
        /// </param>
        /// <param name="failureId">
        /// Primary key identifiers of the Failure to disassociate the Equipment.
        /// </param>
        public Request(List<string> equipmentConfigurationNIds, Guid failureId)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationNIds);

            EquipmentConfigurationNIds = equipmentConfigurationNIds;
            FailureId = failureId;
        }

        /// <summary>
        /// The list of natural key identifiers of the Equipment Configuration.
        /// </summary>
        public List<string> EquipmentConfigurationNIds { get; }

        /// <summary>
        /// Primary key identifiers of the Failure to disassociate the Equipment.
        /// </summary>
        public Guid FailureId { get; }
    }
}
