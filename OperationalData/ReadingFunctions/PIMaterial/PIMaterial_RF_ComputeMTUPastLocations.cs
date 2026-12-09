using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PIMaterial;

/// <summary>
/// Retrieves the list of the Material Tracking Unit Aggregates and pieces of Equipment/Locations that the MTU
/// passed through, providing relative stop time information.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_RF_ComputeMTUPastLocations
    : ReadingFunctionBase<PIMaterial_RF_ComputeMTUPastLocations, PIMaterial_RF_ComputeMTUPastLocations.Request, PIMaterial_RF_ComputeMTUPastLocations.Response>
{
    private PIMaterial_RF_ComputeMTUPastLocations()
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_RF_ComputeMTUPastLocations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the MTU. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the MTU. Maximum length: 255
        /// </summary>
        public string NId { get; }
    }

    /// <summary>
    /// One record returned by PIMaterial_RF_ComputeMTUPastLocations.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Lists the Material Tracking Unit Aggregates and pieces of Equipment/Locations that the MTU passed
        /// through with relative stop-time information.
        /// </summary>
        public List<MTUPastLocation>? MTUPastLocations { get; init; }
    }
}
