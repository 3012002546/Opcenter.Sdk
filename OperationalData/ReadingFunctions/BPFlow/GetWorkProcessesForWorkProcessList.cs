using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.BPFlow;

/// <summary>
/// This reading model is to get the work processes for work process list.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class GetWorkProcessesForWorkProcessList
    : ReadingFunctionBase<GetWorkProcessesForWorkProcessList, GetWorkProcessesForWorkProcessList.Request, GetWorkProcessesForWorkProcessList.Response>
{
    private GetWorkProcessesForWorkProcessList()
    {
    }

    /// <summary>
    /// Input parameters for GetWorkProcessesForWorkProcessList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The list of work process context and eventually of values of releated user field to select work
        /// processes.
        /// </summary>
        public List<ContainerUserFieldParameterType>? WorkProcessContextUserFieldValues { get; init; }
    }

    /// <summary>
    /// One record returned by GetWorkProcessesForWorkProcessList.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the work process.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the work process.
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the work process. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the work process. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Process Definition.
        /// </summary>
        public string? ProcessDefinitionNId { get; init; }

        /// <summary>
        /// The revision of the Process Definition related to the work process. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The date of creation of the work process.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The last modification date of the work process.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The current status of the work process.
        /// </summary>
        public StatusTypeParameterType? Status { get; init; }

        /// <summary>
        /// The link to the parent work process.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkToRevisonedEntity? ParentWorkProcess { get; init; }
    }
}
