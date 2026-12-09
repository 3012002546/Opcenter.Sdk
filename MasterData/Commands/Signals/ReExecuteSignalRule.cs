namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Triggers a Signal Rule with the same input as the execution instance given in input.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class ReExecuteSignalRule
    : AppCommandBase<ReExecuteSignalRule, ReExecuteSignalRule.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReExecuteSignalRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReExecuteSignalRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="signalRuleNId">
        /// The Natural Key Identifier of the Signal Rule for which a new execution instance will be created.
        /// Maximum length: 255
        /// </param>
        /// <param name="parentInstanceId">
        /// The primary key identifier of the Signal Rule Instance to be re-executed.
        /// </param>
        /// <param name="user">
        /// The User who is re-executing the SignalRule Instance. Maximum length: 255
        /// </param>
        /// <param name="reason">
        /// The Reasone why the Signal Rule instance is re-executed. Maximum length: 255
        /// </param>
        /// <param name="initialTrigger">
        /// The Signal Rule Source Input json that is used for re-executing the instance. Maximum length: Max
        /// </param>
        public Request(string signalRuleNId, Guid parentInstanceId, string user, string reason, string initialTrigger)
        {
            ArgumentNullException.ThrowIfNull(signalRuleNId);
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(reason);
            ArgumentNullException.ThrowIfNull(initialTrigger);

            SignalRuleNId = signalRuleNId;
            ParentInstanceId = parentInstanceId;
            User = user;
            Reason = reason;
            InitialTrigger = initialTrigger;
        }

        /// <summary>
        /// The Natural Key Identifier of the Signal Rule for which a new execution instance will be created.
        /// Maximum length: 255
        /// </summary>
        public string SignalRuleNId { get; }

        /// <summary>
        /// The primary key identifier of the Signal Rule Instance to be re-executed.
        /// </summary>
        public Guid ParentInstanceId { get; }

        /// <summary>
        /// The User who is re-executing the SignalRule Instance. Maximum length: 255
        /// </summary>
        public string User { get; }

        /// <summary>
        /// The Reasone why the Signal Rule instance is re-executed. Maximum length: 255
        /// </summary>
        public string Reason { get; }

        /// <summary>
        /// The Signal Rule Source Input json that is used for re-executing the instance. Maximum length: Max
        /// </summary>
        public string InitialTrigger { get; }
    }
}
