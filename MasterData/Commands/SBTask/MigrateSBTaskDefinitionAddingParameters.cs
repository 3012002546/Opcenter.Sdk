namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Update existing Task Definition of Batch type, adding the following parameters: BatchId (Output) BatchName
/// (Input) OrderCategory (Input) OrderId (Input) FormulaName (Input) FormulaVersion (Input) All parameters
/// are String and their value is empty upon creation.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class MigrateSBTaskDefinitionAddingParameters
    : AppCommandBase<MigrateSBTaskDefinitionAddingParameters, MigrateSBTaskDefinitionAddingParameters.Request, MigrateSBTaskDefinitionAddingParameters.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MigrateSBTaskDefinitionAddingParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MigrateSBTaskDefinitionAddingParameters.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by MigrateSBTaskDefinitionAddingParameters.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of Task Definitions that were successfully updated.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of Task Definitions that failed to be updated.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
