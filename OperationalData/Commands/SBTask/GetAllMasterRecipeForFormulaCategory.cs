using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the Master Recipes from the batch system, filtered by one or more Formula Category
/// properties. Data can be retrieved by catching the OnGetFormulaDetails event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllMasterRecipeForFormulaCategory
    : AppCommandBase<GetAllMasterRecipeForFormulaCategory, GetAllMasterRecipeForFormulaCategory.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllMasterRecipeForFormulaCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllMasterRecipeForFormulaCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getAllMasterRecipeForFormulaCategoryArgs">
        /// Formula Category data used to retrieve the formulas from the batch system
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Formula Category is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetAllMasterRecipeForFormulaCategoryArgs getAllMasterRecipeForFormulaCategoryArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getAllMasterRecipeForFormulaCategoryArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getAllMasterRecipeForFormulaCategoryArgs = getAllMasterRecipeForFormulaCategoryArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Formula Category data used to retrieve the formulas from the batch system
        /// </summary>
        public GetAllMasterRecipeForFormulaCategoryArgs getAllMasterRecipeForFormulaCategoryArgs { get; }

        /// <summary>
        /// The name of the Process Cell the Formula Category is assigned to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
