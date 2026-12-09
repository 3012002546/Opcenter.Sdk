using Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates the Design property of an existing Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SaveWorkInstructionDesign
    : AppCommandBase<SaveWorkInstructionDesign, SaveWorkInstructionDesign.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SaveWorkInstructionDesign(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SaveWorkInstructionDesign.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition whose content has to be saved.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition whose content has to be saved.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The detailed content of the Work Instruction Definition to be saved in JSON format. Maximum
        /// length: 2147483647
        /// </summary>
        public string? Model { get; init; }

        /// <summary>
        /// The list of ES Scenarios assigned to the respective Work Instruction Steps.
        /// </summary>
        public List<WI_ESScenerioParameterType>? WI_ESScenarios { get; init; }
    }
}
