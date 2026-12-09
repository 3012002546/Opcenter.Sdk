namespace Opcenter.Sdk.MasterData.ReadingFunctions.WITask;

/// <summary>
/// Gets the Work Instructions which are not associated to any of the Task Definitions.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public sealed class WITask_GetWorkInstructionList
    : ReadingFunctionBase<WITask_GetWorkInstructionList, WITask_GetWorkInstructionList.Request, WITask_GetWorkInstructionList.Response>
{
    private WITask_GetWorkInstructionList()
    {
    }

    /// <summary>
    /// Input parameters for WITask_GetWorkInstructionList.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by WITask_GetWorkInstructionList.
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
        public string? Revision { get; init; }
    }
}
