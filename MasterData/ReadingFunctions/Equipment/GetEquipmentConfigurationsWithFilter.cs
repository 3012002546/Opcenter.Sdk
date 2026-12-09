namespace Opcenter.Sdk.MasterData.ReadingFunctions.Equipment;

/// <summary>
/// This reading function is used by the UI Component, which allows users to modify the Hierarchy structure,
/// also adding and removing nodes. Modifications are persisited on the database, when the user clicks the
/// Save button. Consequently any modifications made when the component is in use, must be provided in input
/// to the reading function along with item to be taken and skipped.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class GetEquipmentConfigurationsWithFilter
    : ReadingFunctionBase<GetEquipmentConfigurationsWithFilter, GetEquipmentConfigurationsWithFilter.Request, GetEquipmentConfigurationsWithFilter.Response>
{
    private GetEquipmentConfigurationsWithFilter()
    {
    }

    /// <summary>
    /// Input parameters for GetEquipmentConfigurationsWithFilter.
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
        /// The list of natural identifiers of the Equipment Configurations that are going to be included in
        /// the Hierarchy.
        /// </summary>
        public List<string>? RemovedNodesNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration that is going to be modified.
        /// </summary>
        public Guid EquipmentGraphConfigurationId { get; }
    }

    /// <summary>
    /// One record returned by GetEquipmentConfigurationsWithFilter.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Equipment Configuration. Maximum length: Max
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the Equipment Configuration. Maximum length: Max
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Configuration. Maximum length: Max
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Type starting from which the Equipment Configuration has
        /// been created. Maximum length: Max
        /// </summary>
        public string? EquipmentTypeNId { get; init; }
    }
}
