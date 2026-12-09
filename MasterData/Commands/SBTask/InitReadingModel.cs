namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Triggers the Reading Model initialization. You could use this command to re-populate the database
/// consequently to a connection failure.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class InitReadingModel
    : AppCommandBase<InitReadingModel, InitReadingModel.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public InitReadingModel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for InitReadingModel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        public Request(string pCellName)
        {
            ArgumentNullException.ThrowIfNull(pCellName);

            PCellName = pCellName;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }
    }
}
