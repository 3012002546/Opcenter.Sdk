using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the list of all Formulas, optionally filtered by specific Master Recipe, Status and Product
/// Name.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadAllFormulasForMasterRecipe
    : AppCommandBase<ReadAllFormulasForMasterRecipe, ReadAllFormulasForMasterRecipe.Request, ReadAllFormulasForMasterRecipe.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadAllFormulasForMasterRecipe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadAllFormulasForMasterRecipe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        /// <param name="getAllFormulasForMasterRecipeArgs">
        /// The request filtering properties.
        /// </param>
        public Request(
            string pCellName,
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.GetAllFormulasForMasterRecipeArgs getAllFormulasForMasterRecipeArgs)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(getAllFormulasForMasterRecipeArgs);

            PCellName = pCellName;
            this.getAllFormulasForMasterRecipeArgs = getAllFormulasForMasterRecipeArgs;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetAllFormulasForMasterRecipeArgs getAllFormulasForMasterRecipeArgs { get; }
    }

    /// <summary>
    /// The result returned by ReadAllFormulasForMasterRecipe.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Formulas.
        /// </summary>
        public List<FormulaGet>? FormulaList { get; init; }
    }
}
