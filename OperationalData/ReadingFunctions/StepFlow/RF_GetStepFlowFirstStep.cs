using Opcenter.Sdk.MasterData.Entitys.Types.StepFlow.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.StepFlow;

/// <summary>
/// Get the first Step of a specific StepFlow.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class RF_GetStepFlowFirstStep
    : ReadingFunctionBase<RF_GetStepFlowFirstStep, RF_GetStepFlowFirstStep.Request, RF_GetStepFlowFirstStep.Response>
{
    private RF_GetStepFlowFirstStep()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetStepFlowFirstStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="stepFlowNId">
        /// Natural identifier of the StepFlow. Maximum length: 255
        /// </param>
        public Request(string stepFlowNId)
        {
            ArgumentNullException.ThrowIfNull(stepFlowNId);

            StepFlowNId = stepFlowNId;
        }

        /// <summary>
        /// Natural identifier of the StepFlow. Maximum length: 255
        /// </summary>
        public string StepFlowNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetStepFlowFirstStep.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// First Step of the given StepFlow that must be executed.
        /// </summary>
        public StepParameterType? FirstStep { get; init; }
    }
}
