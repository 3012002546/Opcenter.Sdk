namespace Opcenter.Sdk.OperationalData.ReadingFunctions.BPFlow;

/// <summary>
/// Retrieves the exisitng Work Process data organizing them in order to show them in a tree structure.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class GetWorkProcedureTree
    : ReadingFunctionBase<GetWorkProcedureTree, GetWorkProcedureTree.Request, GetWorkProcedureTree.Response>
{
    private GetWorkProcedureTree()
    {
    }

    /// <summary>
    /// Input parameters for GetWorkProcedureTree.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by GetWorkProcedureTree.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the Work Process to be retrieved.
        /// </summary>
        public Guid WorkProcessId { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Process to be retrieved. Maximum length: 255
        /// </summary>
        public string WorkProcessNId { get; init; } = string.Empty;

        /// <summary>
        /// The natural key identifier of the current Work Process status. Maximum length: 255
        /// </summary>
        public string? WorkProcessStatusNId { get; init; }

        /// <summary>
        /// The color of the current Work Process status. Maximum length: 255
        /// </summary>
        public string? WorkProcessStatusColor { get; init; }

        /// <summary>
        /// The natural key identifier of the Process Definition the Work Process has been created from.
        /// Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; init; } = string.Empty;

        /// <summary>
        /// The revision of the Process Definition the Work Process has been created from. Maximum length:
        /// 128.
        /// </summary>
        public string ProcessDefinitionRevision { get; init; } = string.Empty;

        /// <summary>
        /// A string composition in ve form ProcessDefinitionNId (rev. ProcessDefinitionRevision) used to
        /// compose the tree. Maximum length: 400
        /// </summary>
        public string ProcessDefinitionLabel { get; init; } = string.Empty;
    }
}
