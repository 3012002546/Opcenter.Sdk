using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the list of all Formulas, optionally filtered by a specific Formula Category and a specific
/// Status.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadAllFormulasForFormulaCategory
    : AppCommandBase<ReadAllFormulasForFormulaCategory, ReadAllFormulasForFormulaCategory.Request, ReadAllFormulasForFormulaCategory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadAllFormulasForFormulaCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadAllFormulasForFormulaCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell, from which data are retrieved. Maximum length: 255
        /// </param>
        /// <param name="getAllFormulasForFormulaCategoryArgs">
        /// The request filtering properties.
        /// </param>
        public Request(
            string pCellName,
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.GetAllFormulaForFormulaCategoryArgs getAllFormulasForFormulaCategoryArgs)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(getAllFormulasForFormulaCategoryArgs);

            PCellName = pCellName;
            this.getAllFormulasForFormulaCategoryArgs = getAllFormulasForFormulaCategoryArgs;
        }

        /// <summary>
        /// The name of the PCell, from which data are retrieved. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetAllFormulaForFormulaCategoryArgs getAllFormulasForFormulaCategoryArgs { get; }
    }

    /// <summary>
    /// The result returned by ReadAllFormulasForFormulaCategory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of retrieved Formulas.
        /// </summary>
        public List<FormulaGet>? FormulaList { get; init; }
    }
}
