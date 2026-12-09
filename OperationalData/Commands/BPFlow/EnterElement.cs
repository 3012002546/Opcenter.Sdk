namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// FOR INTERNAL USE ONLY. Element of Enters a private Work Process Flow Element.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class EnterElement
    : AppCommandBase<EnterElement, EnterElement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EnterElement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EnterElement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="elementId">
        /// The primary key identifier of the Work Process FLow Element.
        /// </param>
        /// <param name="workProcessId">
        /// The primary key identifier of the Work Process.
        /// </param>
        /// <param name="runNumber">
        /// A representation of the trail that led to the Token. Maximum length: 100
        /// </param>
        public Request(Guid elementId, Guid workProcessId, string runNumber)
        {
            ArgumentNullException.ThrowIfNull(runNumber);

            ElementId = elementId;
            WorkProcessId = workProcessId;
            RunNumber = runNumber;
        }

        /// <summary>
        /// The primary key identifier of the Work Process FLow Element.
        /// </summary>
        public Guid ElementId { get; }

        /// <summary>
        /// The primary key identifier of the Work Process.
        /// </summary>
        public Guid WorkProcessId { get; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }

        /// <summary>
        /// A representation of the trail that led to the Token. Maximum length: 100
        /// </summary>
        public string RunNumber { get; }

        /// <summary>
        /// The iteration number during the loop action.
        /// </summary>
        public int? Iteration { get; init; }
    }
}
