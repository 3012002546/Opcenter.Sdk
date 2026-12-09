namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Imports a json file containing the structure of the Hierarchy to be associated to the Equipment Graph
/// Configuration identified by EquipmentGraphConfigurationId. If the structure is empty, the data contained
/// in the json file will be used to build the Hierarchy; otherwise the data will be used to modify the
/// existing structure.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class BulkImportEquipmentHierarchy
    : AppCommandBase<BulkImportEquipmentHierarchy, BulkImportEquipmentHierarchy.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BulkImportEquipmentHierarchy(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BulkImportEquipmentHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGraphConfigurationId">
        /// The primary key identifier of the Equipment Graph Configuration. The Equipment Graph Configuration
        /// type must be Hierarchy.
        /// </param>
        /// <param name="hierarchy">
        /// The json file containing the Hierarchy structure. See SIMATIC IT Unified Architecture User Manual,
        /// for more information on the json file structure. Maximum length: 999999999
        /// </param>
        public Request(Guid equipmentGraphConfigurationId, string hierarchy)
        {
            ArgumentNullException.ThrowIfNull(hierarchy);

            EquipmentGraphConfigurationId = equipmentGraphConfigurationId;
            Hierarchy = hierarchy;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration. The Equipment Graph Configuration
        /// type must be Hierarchy.
        /// </summary>
        public Guid EquipmentGraphConfigurationId { get; }

        /// <summary>
        /// The json file containing the Hierarchy structure. See SIMATIC IT Unified Architecture User Manual,
        /// for more information on the json file structure. Maximum length: 999999999
        /// </summary>
        public string Hierarchy { get; }
    }
}
