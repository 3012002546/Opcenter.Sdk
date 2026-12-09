namespace Opcenter.Sdk.OperationalData.Commands.Label;

/// <summary>
/// Command which sets the State and StateDetails fields of a Label Print History entity.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class SetPrintHistoryState
    : AppCommandBase<SetPrintHistoryState, SetPrintHistoryState.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetPrintHistoryState(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetPrintHistoryState.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelPrintHistoryId">
        /// The primary key identifier of the Label Print History.
        /// </param>
        /// <param name="state">
        /// State of the print. Maximum length: 255
        /// </param>
        public Request(Guid labelPrintHistoryId, string state)
        {
            ArgumentNullException.ThrowIfNull(state);

            LabelPrintHistoryId = labelPrintHistoryId;
            State = state;
        }

        /// <summary>
        /// The primary key identifier of the Label Print History.
        /// </summary>
        public Guid LabelPrintHistoryId { get; }

        /// <summary>
        /// State of the print. Maximum length: 255
        /// </summary>
        public string State { get; }

        /// <summary>
        /// State Details of the print. Maximum length: 255
        /// </summary>
        public string? StateDetails { get; init; }
    }
}
