using Opcenter.Sdk.MasterData.Entitys.Types.Scale.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Scale;

/// <summary>
/// Retrieves basic information about a Scale Configuration
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_RF_GetScaleConfigData
    : ReadingFunctionBase<Scale_RF_GetScaleConfigData, Scale_RF_GetScaleConfigData.Request, Scale_RF_GetScaleConfigData.Response>
{
    private Scale_RF_GetScaleConfigData()
    {
    }

    /// <summary>
    /// Input parameters for Scale_RF_GetScaleConfigData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Id of the EquipmentConfiguration representing the scale.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The Id of the EquipmentConfiguration representing the scale.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by Scale_RF_GetScaleConfigData.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public Scale_ScaleConfiguration? ScaleConfiguration { get; init; }
    }
}
