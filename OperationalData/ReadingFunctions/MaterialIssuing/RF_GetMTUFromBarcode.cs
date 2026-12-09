using Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.MaterialIssuing;

/// <summary>
/// Checks the list for valid MTUNIds and return the matching MTUs.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class RF_GetMTUFromBarcode
    : ReadingFunctionBase<RF_GetMTUFromBarcode, RF_GetMTUFromBarcode.Request, RF_GetMTUFromBarcode.Response>
{
    private RF_GetMTUFromBarcode()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetMTUFromBarcode.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUNIdList">
        /// -
        /// </param>
        public Request(List<string> mTUNIdList)
        {
            ArgumentNullException.ThrowIfNull(mTUNIdList);

            MTUNIdList = mTUNIdList;
        }

        /// <summary>
        /// -
        /// </summary>
        public List<string> MTUNIdList { get; }
    }

    /// <summary>
    /// One record returned by RF_GetMTUFromBarcode.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public List<MTUFromBarcode>? MTUData { get; init; }
    }
}
