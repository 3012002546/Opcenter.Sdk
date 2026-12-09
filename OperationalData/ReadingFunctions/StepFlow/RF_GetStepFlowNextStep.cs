using Opcenter.Sdk.MasterData.Entitys.Types.StepFlow.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.StepFlow;

/// <summary>
/// Get the next Step to execute, based on the given Transaction and the given Step.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class RF_GetStepFlowNextStep
    : ReadingFunctionBase<RF_GetStepFlowNextStep, RF_GetStepFlowNextStep.Request, RF_GetStepFlowNextStep.Response>
{
    private RF_GetStepFlowNextStep()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetStepFlowNextStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="stepFlowNId">
        /// Natural identifier of the StepFlow. Maximum length: 255
        /// </param>
        /// <param name="stepNId">
        /// Natural identifier of the current Step. Maximum length: 255
        /// </param>
        /// <param name="stepTransitionNId">
        /// Natural transition identifier of the current Step. Maximum length: 255
        /// </param>
        public Request(string stepFlowNId, string stepNId, string stepTransitionNId)
        {
            ArgumentNullException.ThrowIfNull(stepFlowNId);
            ArgumentNullException.ThrowIfNull(stepNId);
            ArgumentNullException.ThrowIfNull(stepTransitionNId);

            StepFlowNId = stepFlowNId;
            StepNId = stepNId;
            StepTransitionNId = stepTransitionNId;
        }

        /// <summary>
        /// Natural identifier of the StepFlow. Maximum length: 255
        /// </summary>
        public string StepFlowNId { get; }

        /// <summary>
        /// Natural identifier of the current Step. Maximum length: 255
        /// </summary>
        public string StepNId { get; }

        /// <summary>
        /// Natural transition identifier of the current Step. Maximum length: 255
        /// </summary>
        public string StepTransitionNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetStepFlowNextStep.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Next Step of the given StepFlow that must be executed.
        /// </summary>
        public StepParameterType? NextStep { get; init; }
    }
}
