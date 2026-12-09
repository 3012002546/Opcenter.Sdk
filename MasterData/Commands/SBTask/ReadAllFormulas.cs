using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the list of all Formulas. You can filter the results by formula status.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadAllFormulas
    : AppCommandBase<ReadAllFormulas, ReadAllFormulas.Request, ReadAllFormulas.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadAllFormulas(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadAllFormulas.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell, from which data are retrieved. Maximum length: 255
        /// </param>
        public Request(string pCellName)
        {
            ArgumentNullException.ThrowIfNull(pCellName);

            PCellName = pCellName;
        }

        /// <summary>
        /// The name of the PCell, from which data are retrieved. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetAllFormulaArgs? getAllFormulaArgs { get; init; }
    }

    /// <summary>
    /// The result returned by ReadAllFormulas.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Formulas.
        /// </summary>
        public List<FormulaGet>? FormulaList { get; init; }
    }
}
