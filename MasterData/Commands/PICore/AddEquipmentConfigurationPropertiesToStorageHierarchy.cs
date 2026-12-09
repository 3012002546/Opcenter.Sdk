using Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Assigns to the Storage Hierarchy the configuration properties that must be applied to the included
/// Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddEquipmentConfigurationPropertiesToStorageHierarchy
    : AppCommandBase<AddEquipmentConfigurationPropertiesToStorageHierarchy, AddEquipmentConfigurationPropertiesToStorageHierarchy.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddEquipmentConfigurationPropertiesToStorageHierarchy(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddEquipmentConfigurationPropertiesToStorageHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="storageHierarchyNId">
        /// The natural key Identifier of the Storage Hierarchy. Maximum length: 255
        /// </param>
        /// <param name="properties">
        /// The set of properties that must be applied to the Equipment, which belong to the specified Storage
        /// Hierarchy.
        /// </param>
        public Request(
            string storageHierarchyNId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts.PropertyWithAttributesParameterType> properties)
        {
            ArgumentNullException.ThrowIfNull(storageHierarchyNId);
            ArgumentNullException.ThrowIfNull(properties);

            StorageHierarchyNId = storageHierarchyNId;
            Properties = properties;
        }

        /// <summary>
        /// The natural key Identifier of the Storage Hierarchy. Maximum length: 255
        /// </summary>
        public string StorageHierarchyNId { get; }

        /// <summary>
        /// The set of properties that must be applied to the Equipment, which belong to the specified Storage
        /// Hierarchy.
        /// </summary>
        public List<PropertyWithAttributesParameterType> Properties { get; }

        /// <summary>
        /// Specifies how the Configuration Properties must be applied to the Storage Hierarchy.
        /// </summary>
        public List<StorageHierarchyEquipmentConfigurationPropertySetupParameterType>? EquipmentConfigurations { get; init; }
    }
}
