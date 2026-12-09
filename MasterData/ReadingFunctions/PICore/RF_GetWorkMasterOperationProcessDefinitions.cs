namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Retrieve main properties of the ProcessDefinition of a specified WorkMasterOperation
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkMasterOperationProcessDefinitions
    : ReadingFunctionBase<RF_GetWorkMasterOperationProcessDefinitions, RF_GetWorkMasterOperationProcessDefinitions.Request, RF_GetWorkMasterOperationProcessDefinitions.Response>
{
    private RF_GetWorkMasterOperationProcessDefinitions()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkMasterOperationProcessDefinitions.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterOperationId">
        /// The unique key identifier of the Work Master Operation.
        /// </param>
        public Request(Guid workMasterOperationId)
        {
            WorkMasterOperationId = workMasterOperationId;
        }

        /// <summary>
        /// The unique key identifier of the Work Master Operation.
        /// </summary>
        public Guid WorkMasterOperationId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkMasterOperationProcessDefinitions.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionNId { get; init; }

        /// <summary>
        /// The revision of the Process Definition. If this field is empty, the current revision of the
        /// Process Definition is used. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The time of creation of the Process Definition.
        /// </summary>
        public DateTimeOffset CreatedOn { get; init; }

        /// <summary>
        /// The time of the last update of the Process Definition.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The name of the Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionName { get; init; }

        /// <summary>
        /// Specifies whether the ProcessDefinition should be treated as manual and not executed automatically
        /// </summary>
        public bool? IsForManualExecution { get; init; }
    }
}
