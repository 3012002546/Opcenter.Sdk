namespace Opcenter.Sdk.OperationalData.Commands.Task;

/// <summary>
/// FOR INTERNAL USE ONLY. Checks if a Sequence Step has been completed.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class CheckSequenceStepCompleted
    : AppCommandBase<CheckSequenceStepCompleted, CheckSequenceStepCompleted.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CheckSequenceStepCompleted(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CheckSequenceStepCompleted.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sectionToken">
        /// Token used to identify a step. Maximum length: 255
        /// </param>
        /// <param name="block">
        /// True if the Task does not match the exit condition and it cannot be repeated anymore.
        /// </param>
        /// <param name="siblingCount">
        /// Number of Tasks in the step.
        /// </param>
        /// <param name="taskFlow">
        /// The identifier of the Task Flow. Maximum length: 255
        /// </param>
        /// <param name="sequence">
        /// The information on the completed Sequence Step.
        /// </param>
        /// <param name="blockAndContinue">
        /// True if the Task does not match the exit condition but it can be repeated.
        /// </param>
        /// <param name="isLastStep">
        /// Indicates if the completed Sequence Step is the last Sequence Step in the Task Flow.
        /// </param>
        public Request(
            string sectionToken,
            bool block,
            int siblingCount,
            string taskFlow,
            int sequence,
            bool blockAndContinue,
            bool isLastStep)
        {
            ArgumentNullException.ThrowIfNull(sectionToken);
            ArgumentNullException.ThrowIfNull(taskFlow);

            SectionToken = sectionToken;
            Block = block;
            SiblingCount = siblingCount;
            TaskFlow = taskFlow;
            Sequence = sequence;
            BlockAndContinue = blockAndContinue;
            IsLastStep = isLastStep;
        }

        /// <summary>
        /// Token used to identify a step. Maximum length: 255
        /// </summary>
        public string SectionToken { get; }

        /// <summary>
        /// True if the Task does not match the exit condition and it cannot be repeated anymore.
        /// </summary>
        public bool Block { get; }

        /// <summary>
        /// Number of Tasks in the step.
        /// </summary>
        public int SiblingCount { get; }

        /// <summary>
        /// The identifier of the Task Flow. Maximum length: 255
        /// </summary>
        public string TaskFlow { get; }

        /// <summary>
        /// The information on the completed Sequence Step.
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// True if the Task does not match the exit condition but it can be repeated.
        /// </summary>
        public bool BlockAndContinue { get; }

        /// <summary>
        /// Indicates if the completed Sequence Step is the last Sequence Step in the Task Flow.
        /// </summary>
        public bool IsLastStep { get; }

        /// <summary>
        /// The unique identifier of the chain in which the command was called.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
