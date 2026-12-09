namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Gets the Equipment Configuration and Equipment Specification of a specified Work Master Operation.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetEquipmentConfigurationAndEquipmentSpecification
    : ReadingFunctionBase<RF_GetEquipmentConfigurationAndEquipmentSpecification, RF_GetEquipmentConfigurationAndEquipmentSpecification.Request, RF_GetEquipmentConfigurationAndEquipmentSpecification.Response>
{
    private RF_GetEquipmentConfigurationAndEquipmentSpecification()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetEquipmentConfigurationAndEquipmentSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// -
        /// </param>
        public Request(Guid workMasterOperationId)
        {
            WorkMasterOperationId = workMasterOperationId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid WorkMasterOperationId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetEquipmentConfigurationAndEquipmentSpecification.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? EquipmentType { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Level { get; init; }

        /// <summary>
        /// - Maximum length: 512
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? SpecificationTag { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public int? Sequence { get; init; }
    }
}
