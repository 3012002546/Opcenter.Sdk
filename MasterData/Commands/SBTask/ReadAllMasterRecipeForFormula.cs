using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the list of all Master Recipes, optionally filtered by specific Name and Version, Status,
/// Product Name and Formula.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadAllMasterRecipeForFormula
    : AppCommandBase<ReadAllMasterRecipeForFormula, ReadAllMasterRecipeForFormula.Request, ReadAllMasterRecipeForFormula.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadAllMasterRecipeForFormula(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadAllMasterRecipeForFormula.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        /// <param name="getAllMasterRecipeForFormulaArgs">
        /// The request filtering properties.
        /// </param>
        public Request(
            string pCellName,
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.GetAllMasterRecipeForFormulaArgs getAllMasterRecipeForFormulaArgs)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(getAllMasterRecipeForFormulaArgs);

            PCellName = pCellName;
            this.getAllMasterRecipeForFormulaArgs = getAllMasterRecipeForFormulaArgs;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetAllMasterRecipeForFormulaArgs getAllMasterRecipeForFormulaArgs { get; }

        /// <summary>
        /// The name assigned to the Formula Category. Maximum length: Max
        /// </summary>
        public string? FormulaCategory { get; init; }
    }

    /// <summary>
    /// The result returned by ReadAllMasterRecipeForFormula.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Master Recipes.
        /// </summary>
        public List<MasterRecipeGet>? MasterRecipeList { get; init; }
    }
}
