using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Reads all master recipe, together with the associated Formulas and Formula Categories. The command may
/// trace the following errors/warnings:
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadAllMasterRecipeFormulaAndCategory
    : AppCommandBase<ReadAllMasterRecipeFormulaAndCategory, ReadAllMasterRecipeFormulaAndCategory.Request, ReadAllMasterRecipeFormulaAndCategory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadAllMasterRecipeFormulaAndCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadAllMasterRecipeFormulaAndCategory.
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

    /// <summary>
    /// The result returned by ReadAllMasterRecipeFormulaAndCategory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Master Recipes and Categories.
        /// </summary>
        public List<MasterRecipeFormulaAndCategoryGet>? MasterRecipeFormulaAndCategoryList { get; init; }
    }
}
