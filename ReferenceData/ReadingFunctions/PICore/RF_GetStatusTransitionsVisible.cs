namespace Opcenter.Sdk.ReferenceData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the visible transition verbs for a source status and state machine.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetStatusTransitionsVisible
    : ReadingFunctionBase<RF_GetStatusTransitionsVisible,
        RF_GetStatusTransitionsVisible.Request, RF_GetStatusTransitionsVisible.Response>
{
    private RF_GetStatusTransitionsVisible()
    {
    }

    /// <summary>
    /// Input parameters for the visible status transitions.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates a request for a source status in the specified state machine.
        /// </summary>
        /// <param name="sourceStatusNId">
        /// The natural identifier of the source status. Maximum length is 255.
        /// </param>
        /// <param name="stateMachineNId">
        /// The natural identifier of the state machine. Maximum length is 255.
        /// </param>
        public Request(string sourceStatusNId, string stateMachineNId)
        {
            ArgumentNullException.ThrowIfNull(sourceStatusNId);
            ArgumentNullException.ThrowIfNull(stateMachineNId);

            SourceStatusNId = sourceStatusNId;
            StateMachineNId = stateMachineNId;
        }

        /// <summary>
        /// The natural identifier of the source status.
        /// </summary>
        public string SourceStatusNId { get; }

        /// <summary>
        /// The natural identifier of the state machine.
        /// </summary>
        public string StateMachineNId { get; }
    }

    /// <summary>
    /// One visible transition returned by the Reading Function.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The verb that identifies the transition action.
        /// </summary>
        public string Verb { get; init; } = string.Empty;
    }
}
