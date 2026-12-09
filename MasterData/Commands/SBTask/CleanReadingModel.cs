namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Removes all the information of the Master Recipes and the related Formulas.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class CleanReadingModel
    : AppCommandBase<CleanReadingModel, CleanReadingModel.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CleanReadingModel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CleanReadingModel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The name of the PCell which can be optionally used to filer the records tor emove. Maximum length:
        /// 255
        /// </summary>
        public string? PCellName { get; init; }
    }
}
