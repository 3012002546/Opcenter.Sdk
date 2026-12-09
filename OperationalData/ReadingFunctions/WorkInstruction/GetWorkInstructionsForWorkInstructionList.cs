using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Gets Work Instructions for Work Instruction List.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetWorkInstructionsForWorkInstructionList
    : ReadingFunctionBase<GetWorkInstructionsForWorkInstructionList, GetWorkInstructionsForWorkInstructionList.Request, GetWorkInstructionsForWorkInstructionList.Response>
{
    private GetWorkInstructionsForWorkInstructionList()
    {
    }

    /// <summary>
    /// Input parameters for GetWorkInstructionsForWorkInstructionList.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by GetWorkInstructionsForWorkInstructionList.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the Work Instruction.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Instruction. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the Work Instruction. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Instruction. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Defintion related to the Work Instruction.
        /// Maximum length: 255
        /// </summary>
        public string? WorkInstructionDefinitionNId { get; init; }

        /// <summary>
        /// The revision of the Work Instruction Definition related to the Work Instruction. Maximum length:
        /// 128.
        /// </summary>
        public string? WorkInstructionDefinitionRevision { get; init; }

        /// <summary>
        /// The creation date time of the Work Instruction.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The last modification date time of the Work Instruction.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// Indicates the current status of the Work Instruction (Created, InEditing, Completed).
        /// </summary>
        public StatusTypeParameterType? Status { get; init; }
    }
}
