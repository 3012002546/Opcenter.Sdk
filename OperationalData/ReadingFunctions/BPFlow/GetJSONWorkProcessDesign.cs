using Opcenter.Sdk.OperationalData.Entitys.Types.BPFlow.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.BPFlow;

/// <summary>
/// Retrieves the work process model in JSON format
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class GetJSONWorkProcessDesign
    : ReadingFunctionBase<GetJSONWorkProcessDesign, GetJSONWorkProcessDesign.Request, GetJSONWorkProcessDesign.Response>
{
    private GetJSONWorkProcessDesign()
    {
    }

    /// <summary>
    /// Input parameters for GetJSONWorkProcessDesign.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Process.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Process.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by GetJSONWorkProcessDesign.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The structure of the Business Process Model. Maximum length: 2147483647
        /// </summary>
        public string? Model { get; init; }

        /// <summary>
        /// The list of relevant information for work process execution.
        /// </summary>
        public List<HistoricalTokenStructure>? Tokens { get; init; }
    }
}
