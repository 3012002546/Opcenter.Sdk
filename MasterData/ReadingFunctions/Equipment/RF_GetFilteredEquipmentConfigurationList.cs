using Opcenter.Sdk.MasterData.Entitys.Types.Equipment.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Equipment;

/// <summary>
/// This reading function is used by the UI Component, which allows users to modify the Hierarchy structure,
/// also adding and removing nodes. Modifications are persisited on the database, when the user clicks the
/// Save button. Consequently any modifications made when the component is in use, must be provided in input
/// to the reading function.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class RF_GetFilteredEquipmentConfigurationList
    : ReadingFunctionBase<RF_GetFilteredEquipmentConfigurationList, RF_GetFilteredEquipmentConfigurationList.Request, RF_GetFilteredEquipmentConfigurationList.Response>
{
    private RF_GetFilteredEquipmentConfigurationList()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetFilteredEquipmentConfigurationList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGraphConfigurationId">
        /// The primary key identifier of the Equipment Graph Configuration that is going to be modified.
        /// </param>
        public Request(Guid equipmentGraphConfigurationId)
        {
            EquipmentGraphConfigurationId = equipmentGraphConfigurationId;
        }

        /// <summary>
        /// The list of natural identifiers of the Equipment Configurations that are going to be included in
        /// the Hierarchy.
        /// </summary>
        public List<string>? AddedNodesNId { get; init; }

        /// <summary>
        /// The number of pages that contain the list of Equipment Configurations.
        /// </summary>
        public int? Page { get; init; }

        /// <summary>
        /// The number of items contained in each page.
        /// </summary>
        public int? ItemsPerPage { get; init; }

        /// <summary>
        /// The list of natural identifiers of the Equipment Configurations that are going to be included in
        /// the Hierarchy.
        /// </summary>
        public List<string>? RemovedNodesNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration that is going to be modified.
        /// </summary>
        public Guid EquipmentGraphConfigurationId { get; }

        /// <summary>
        /// The filter applied to select specific Equipment Configurations. Maximum length: 255
        /// </summary>
        public string? Filter { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetFilteredEquipmentConfigurationList.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The list of Equipment Configurations that can be added to an Equipment Graph Configuration.
        /// </summary>
        public List<EquipmentConfigurationParameterType>? EquipmentConfigurationList { get; init; }

        /// <summary>
        /// The count of Equipment Configurations that can be added to an Equipment Graph Configuration.
        /// </summary>
        public int? EquipmentConfigurationsCount { get; init; }
    }
}
