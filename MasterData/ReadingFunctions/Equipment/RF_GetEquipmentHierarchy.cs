namespace Opcenter.Sdk.MasterData.ReadingFunctions.Equipment;

/// <summary>
/// Returns all the Equipment Configurations contained in the Equipment Hierarchy, or in part of it, according
/// to the value specified for the ReturnOneLevel parameter. The Equipment Hierarchy is identified by the
/// Equipment Graph Configuration Id, which is provided as an input parameter.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class RF_GetEquipmentHierarchy
    : ReadingFunctionBase<RF_GetEquipmentHierarchy, RF_GetEquipmentHierarchy.Request, RF_GetEquipmentHierarchy.Response>
{
    private RF_GetEquipmentHierarchy()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetEquipmentHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGraphConfigurationId">
        /// The primary key identifier of the Equipment Graph Configuration.
        /// </param>
        /// <param name="returnOneLevel">
        /// TRUE if only the first level children of the specified parent node must be retrieved; FALSE if the
        /// sub hierarchy starting from the specified parent node must be retrieved.
        /// </param>
        public Request(Guid equipmentGraphConfigurationId, bool returnOneLevel)
        {
            EquipmentGraphConfigurationId = equipmentGraphConfigurationId;
            ReturnOneLevel = returnOneLevel;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration.
        /// </summary>
        public Guid EquipmentGraphConfigurationId { get; }

        /// <summary>
        /// The natural identifier of the node whose children must be retrieved. Maximum length: 255
        /// </summary>
        public string? ParentEquipmentNodeNId { get; init; }

        /// <summary>
        /// TRUE if only the first level children of the specified parent node must be retrieved; FALSE if the
        /// sub hierarchy starting from the specified parent node must be retrieved.
        /// </summary>
        public bool ReturnOneLevel { get; }
    }

    /// <summary>
    /// One record returned by RF_GetEquipmentHierarchy.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The list of Equipment Configurations contained in the Equipment Hierarchy calculated starting from
        /// the specified Equipment Graph Configuration. Maximum length: 255
        /// </summary>
        public string? EquipmentHierarchy { get; init; }

        /// <summary>
        /// The list of the natural identifiers of the Equipment Configurations contained in the Equipment
        /// Hierarchy calculated starting from the specified Equipment Graph Configuration.
        /// </summary>
        public List<string>? EquipmentNIds { get; init; }
    }
}
