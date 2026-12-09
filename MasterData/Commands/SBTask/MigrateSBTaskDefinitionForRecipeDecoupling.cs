namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Updates the existing Batch Task Definition, adding the ParameterId and DataTypeId properties to each Task
/// Definition Parameter. If you specify the Top value in input, the command retrieves and updates only a
/// number of Task Definition Parameters up to the value you have inserted. This is intended for those use
/// cases where the system resources may suffer due to the command execution on a large number of Task
/// Definition Parameters. You can start by setting a value for the Top input field (for example 1000); upon
/// each command execution, the output field NbToProcess will prompt the total number of Task Definition
/// Parameters that require to be updated, thus letting you tune an appropriate value for the Top input
/// parameter for subsequent command call, if required. Each time you call the command and a set of Task
/// Definition Parameters is updated, the value for the output field NbToProcess will be lowered accordingly.
/// The command:
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class MigrateSBTaskDefinitionForRecipeDecoupling
    : AppCommandBase<MigrateSBTaskDefinitionForRecipeDecoupling, MigrateSBTaskDefinitionForRecipeDecoupling.Request, MigrateSBTaskDefinitionForRecipeDecoupling.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MigrateSBTaskDefinitionForRecipeDecoupling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MigrateSBTaskDefinitionForRecipeDecoupling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The maximum number of Batch Task Definition Parameters the command will retrieve.
        /// </summary>
        public int? Top { get; init; }
    }

    /// <summary>
    /// The result returned by MigrateSBTaskDefinitionForRecipeDecoupling.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The total number of Batch Task Definition Parameters still to be updated.
        /// </summary>
        public int? NbToProcess { get; init; }

        /// <summary>
        /// The total number of Batch Task Definition Parameters updated by the current execution of the
        /// command.
        /// </summary>
        public int? NbProcessed { get; init; }
    }
}
