using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Retrieves the Work Instruction Runtime Instance Viewer details
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class RetrieveWorkInstructionInstanceViewerDetails
    : ReadingFunctionBase<RetrieveWorkInstructionInstanceViewerDetails, RetrieveWorkInstructionInstanceViewerDetails.Request, RetrieveWorkInstructionInstanceViewerDetails.Response>
{
    private RetrieveWorkInstructionInstanceViewerDetails()
    {
    }

    /// <summary>
    /// Input parameters for RetrieveWorkInstructionInstanceViewerDetails.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workInstruction_Id">
        /// -
        /// </param>
        public Request(Guid workInstruction_Id)
        {
            WorkInstruction_Id = workInstruction_Id;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid WorkInstruction_Id { get; }
    }

    /// <summary>
    /// One record returned by RetrieveWorkInstructionInstanceViewerDetails.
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
        public string? WorkInstructionDefinitionNId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? WorkInstructionDefinitionRevision { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsReEditEnabled { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public StatusTypeParameterType? Status { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<SectionParameterType>? Sections { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }
    }
}
