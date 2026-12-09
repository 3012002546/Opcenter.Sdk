namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Gets all the Referenced Materials configured on the Inspection Definition along with its Unit of Measure.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetReferencedMaterialsForInspectionDefinition
    : ReadingFunctionBase<GetReferencedMaterialsForInspectionDefinition, GetReferencedMaterialsForInspectionDefinition.Request, GetReferencedMaterialsForInspectionDefinition.Response>
{
    private GetReferencedMaterialsForInspectionDefinition()
    {
    }

    /// <summary>
    /// Input parameters for GetReferencedMaterialsForInspectionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentation_Id">
        /// The primary key identifier of the Characteristic Representation.
        /// </param>
        public Request(Guid characteristicRepresentation_Id)
        {
            CharacteristicRepresentation_Id = characteristicRepresentation_Id;
        }

        /// <summary>
        /// The primary key identifier of the Characteristic Representation.
        /// </summary>
        public Guid CharacteristicRepresentation_Id { get; }
    }

    /// <summary>
    /// One record returned by GetReferencedMaterialsForInspectionDefinition.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Referenced Material. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The revision of the Referenced Material Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// The unit of measure used to express the quantity of Referenced Material. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// The quantity of the Referenced Material configured on the Inspection Order.
        /// </summary>
        public decimal? QuantityValue { get; init; }

        /// <summary>
        /// The name of the Referenced Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// A flag to indicate if the Referenced Material is marked as current.
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// A flag to indicate if the Referenced Material is marked as locked.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// The date of creation of the Material.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date of last update on the Material.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The lower tolerance value of Variable Characteristic based on the Material.
        /// </summary>
        public decimal? LowerToleranceValue { get; init; }

        /// <summary>
        /// The upper tolerance value of Variable Characteristic based on the Material.
        /// </summary>
        public decimal? UpperToleranceValue { get; init; }

        /// <summary>
        /// The nominal tolerance value of Variable Characteristic based on the Material.
        /// </summary>
        public decimal? NominalValue { get; init; }

        /// <summary>
        /// The unit of measure used to express the tolerance of Referenced Material. Maximum length: 255
        /// </summary>
        public string? LimitUoMNId { get; init; }
    }
}
