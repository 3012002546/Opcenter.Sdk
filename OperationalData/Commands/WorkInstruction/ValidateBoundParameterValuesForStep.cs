using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Calls the ValidateBoundParameterValuesForStep public command in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ValidateBoundParameterValuesForStep
    : AppCommandBase<ValidateBoundParameterValuesForStep, ValidateBoundParameterValuesForStep.Request, ValidateBoundParameterValuesForStep.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ValidateBoundParameterValuesForStep(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ValidateBoundParameterValuesForStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workInstructionId">
        /// The primary key identifier of the Work Instruction.
        /// </param>
        /// <param name="sectionNId">
        /// The natural key identifier of the Work Instruction Section. Maximum length: 255
        /// </param>
        /// <param name="stepNId">
        /// The natural key identifier of the Work Instruction Step. Maximum length: 255
        /// </param>
        public Request(Guid workInstructionId, string sectionNId, string stepNId)
        {
            ArgumentNullException.ThrowIfNull(sectionNId);
            ArgumentNullException.ThrowIfNull(stepNId);

            WorkInstructionId = workInstructionId;
            SectionNId = sectionNId;
            StepNId = stepNId;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction.
        /// </summary>
        public Guid WorkInstructionId { get; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Section. Maximum length: 255
        /// </summary>
        public string SectionNId { get; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Step. Maximum length: 255
        /// </summary>
        public string StepNId { get; }
    }

    /// <summary>
    /// The result returned by ValidateBoundParameterValuesForStep.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of warning messages when the resolution of bound parameter fails.
        /// </summary>
        public List<BoundParameterResolutionWarningParameterType>? WarningMessages { get; init; }
    }
}
