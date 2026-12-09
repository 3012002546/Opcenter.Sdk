namespace Opcenter.Sdk.MasterData.ReadingFunctions.Defect;

/// <summary>
/// Get all children linked to a Failure
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class GetFailures
    : ReadingFunctionBase<GetFailures, GetFailures.Request, GetFailures.Response>
{
    private GetFailures()
    {
    }

    /// <summary>
    /// Input parameters for GetFailures.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The primary key identifier of the failure Maximum length: 255
        /// </summary>
        public string? FailureId { get; init; }
    }

    /// <summary>
    /// One record returned by GetFailures.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the failure
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the failure Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// Additional information on the failure Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// True if Failure has children
        /// </summary>
        public bool? HasChildren { get; init; }

        /// <summary>
        /// The name of the failure Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the failure Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
