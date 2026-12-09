namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Calls the GetIsDefaultTemplateDetails Reading Function in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetIsDefaultTemplateDetails
    : ReadingFunctionBase<GetIsDefaultTemplateDetails, GetIsDefaultTemplateDetails.Request, GetIsDefaultTemplateDetails.Response>
{
    private GetIsDefaultTemplateDetails()
    {
    }

    /// <summary>
    /// Input parameters for GetIsDefaultTemplateDetails.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by GetIsDefaultTemplateDetails.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Template { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsDefaultTemplate { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }
    }
}
