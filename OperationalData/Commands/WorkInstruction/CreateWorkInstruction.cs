using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates a new Work Instruction.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateWorkInstruction
    : AppCommandBase<CreateWorkInstruction, CreateWorkInstruction.Request, CreateWorkInstruction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkInstruction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkInstruction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the new Work Instruction. Maximum length: 255
        /// </param>
        /// <param name="workInstructionDefinitionNId">
        /// The natural key identifier of the Work Instruction Definition from which the Work Instruction has
        /// been created. Maximum length: 255
        /// </param>
        public Request(string nId, string workInstructionDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(workInstructionDefinitionNId);

            NId = nId;
            WorkInstructionDefinitionNId = workInstructionDefinitionNId;
        }

        /// <summary>
        /// The natural key identifier of the new Work Instruction. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Work Instruction. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Instruction. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Definition from which the Work Instruction has
        /// been created. Maximum length: 255
        /// </summary>
        public string WorkInstructionDefinitionNId { get; }

        /// <summary>
        /// The revision of the Work Instruction Definition. Maximum length: 255
        /// </summary>
        public string? WorkInstructionDefinitionRevision { get; init; }

        /// <summary>
        /// List of values to be assigned to the Parameters.
        /// </summary>
        public List<ParameterValueParameterType>? ParameterValues { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsReEditEnabled { get; init; }
    }

    /// <summary>
    /// The result returned by CreateWorkInstruction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Work Instruction.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
