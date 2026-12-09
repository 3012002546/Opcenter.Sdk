using Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Calls the RF_GetHazardAndSafetyConfigurationsLinkedToEntity Reading Function in the HazardAndSafety App.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetHazardAndSafetyConfigurationsLinkedToEntity
    : ReadingFunctionBase<RF_GetHazardAndSafetyConfigurationsLinkedToEntity, RF_GetHazardAndSafetyConfigurationsLinkedToEntity.Request, RF_GetHazardAndSafetyConfigurationsLinkedToEntity.Response>
{
    private RF_GetHazardAndSafetyConfigurationsLinkedToEntity()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetHazardAndSafetyConfigurationsLinkedToEntity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="entityId">
        /// -
        /// </param>
        public Request(Guid entityId)
        {
            EntityId = entityId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid EntityId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetHazardAndSafetyConfigurationsLinkedToEntity.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public List<PictogramParameterType>? HazardAndSafetyPictograms { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<StatementParameterType>? HazardAndSafetyStatements { get; init; }
    }
}
