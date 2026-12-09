using Opcenter.Sdk.MasterData.Entitys.Types.HazardAndSafety.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.HazardAndSafety;

/// <summary>
/// Retrieves each ConfigurationEntityLink related to a Material.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class RF_GetHazardAndSafetyConfigurationsOfMaterial
    : ReadingFunctionBase<RF_GetHazardAndSafetyConfigurationsOfMaterial, RF_GetHazardAndSafetyConfigurationsOfMaterial.Request, RF_GetHazardAndSafetyConfigurationsOfMaterial.Response>
{
    private RF_GetHazardAndSafetyConfigurationsOfMaterial()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetHazardAndSafetyConfigurationsOfMaterial.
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
    /// One record returned by RF_GetHazardAndSafetyConfigurationsOfMaterial.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public List<HazardAndSafetyConfigurationToBeDisplayed> Configurations { get; init; } = null!;
    }
}
