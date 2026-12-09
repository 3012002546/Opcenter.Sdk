using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves the Master Recipe from the batch system, filtered by one or more Formula properties. Only one
/// Master Recipe can match with the provided filtering.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllMasterRecipeForFormula
    : AppCommandBase<GetAllMasterRecipeForFormula, GetAllMasterRecipeForFormula.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllMasterRecipeForFormula(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllMasterRecipeForFormula.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getAllMasterRecipeForFormulaArgs">
        /// Formula data used to retrieve the master recipe from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Formula is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetAllMasterRecipeForFormulaArgs getAllMasterRecipeForFormulaArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getAllMasterRecipeForFormulaArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getAllMasterRecipeForFormulaArgs = getAllMasterRecipeForFormulaArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Formula data used to retrieve the master recipe from the batch system.
        /// </summary>
        public GetAllMasterRecipeForFormulaArgs getAllMasterRecipeForFormulaArgs { get; }

        /// <summary>
        /// The name of the Process Cell the Formula is assigned to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
