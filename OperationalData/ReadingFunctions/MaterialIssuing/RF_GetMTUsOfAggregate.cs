using Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.MaterialIssuing;

/// <summary>
/// Calls the RF_GetMTUsOfAggregate Reading Function in the MaterialIssuing App.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class RF_GetMTUsOfAggregate
    : ReadingFunctionBase<RF_GetMTUsOfAggregate, RF_GetMTUsOfAggregate.Request, RF_GetMTUsOfAggregate.Response>
{
    private RF_GetMTUsOfAggregate()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetMTUsOfAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUAggregateNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string mTUAggregateNId)
        {
            ArgumentNullException.ThrowIfNull(mTUAggregateNId);

            MTUAggregateNId = mTUAggregateNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string MTUAggregateNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetMTUsOfAggregate.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public List<MTUFromBarcode>? MTUs { get; init; }
    }
}
