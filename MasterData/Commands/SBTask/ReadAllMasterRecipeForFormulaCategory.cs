using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the list of all Master Recipes, optionally filtered by a specific Name and Version, a specific
/// Product Name, a specific Status and a specific Formula Category.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadAllMasterRecipeForFormulaCategory
    : AppCommandBase<ReadAllMasterRecipeForFormulaCategory, ReadAllMasterRecipeForFormulaCategory.Request, ReadAllMasterRecipeForFormulaCategory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadAllMasterRecipeForFormulaCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadAllMasterRecipeForFormulaCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        /// <param name="getAllMasterRecipeForFormulaCategoryArgs">
        /// The request filtering properties.
        /// </param>
        public Request(
            string pCellName,
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.GetAllMasterRecipeForFormulaCategoryArgs getAllMasterRecipeForFormulaCategoryArgs)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(getAllMasterRecipeForFormulaCategoryArgs);

            PCellName = pCellName;
            this.getAllMasterRecipeForFormulaCategoryArgs = getAllMasterRecipeForFormulaCategoryArgs;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetAllMasterRecipeForFormulaCategoryArgs getAllMasterRecipeForFormulaCategoryArgs { get; }
    }

    /// <summary>
    /// The result returned by ReadAllMasterRecipeForFormulaCategory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Master Recipes.
        /// </summary>
        public List<MasterRecipeGet>? MasterRecipeList { get; init; }
    }
}
