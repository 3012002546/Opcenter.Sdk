using Opcenter.Sdk.MasterData.Entitys.Types.CHR_OPCUA_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WIForOPCUA;

/// <summary>
/// Associates the Automation Node Instance with a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WIForOPCUA)]
public sealed class WIForOPCUA_AssociateAutomationNodeInstanceToCharacteristicRepresentation
    : AppCommandBase<WIForOPCUA_AssociateAutomationNodeInstanceToCharacteristicRepresentation, WIForOPCUA_AssociateAutomationNodeInstanceToCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WIForOPCUA_AssociateAutomationNodeInstanceToCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WIForOPCUA_AssociateAutomationNodeInstanceToCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentationId">
        /// The identifier of the Characteristic Representation.
        /// </param>
        /// <param name="equipmentAutomationNodeInstanceType">
        /// A list of details of Equipment and Automation Node Instance.
        /// </param>
        public Request(
            Guid characteristicRepresentationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.CHR_OPCUA_MS.Contracts.EquipmentAutomationNodeInstanceType> equipmentAutomationNodeInstanceType)
        {
            ArgumentNullException.ThrowIfNull(equipmentAutomationNodeInstanceType);

            CharacteristicRepresentationId = characteristicRepresentationId;
            EquipmentAutomationNodeInstanceType = equipmentAutomationNodeInstanceType;
        }

        /// <summary>
        /// The identifier of the Characteristic Representation.
        /// </summary>
        public Guid CharacteristicRepresentationId { get; }

        /// <summary>
        /// A list of details of Equipment and Automation Node Instance.
        /// </summary>
        public List<EquipmentAutomationNodeInstanceType> EquipmentAutomationNodeInstanceType { get; }
    }
}
