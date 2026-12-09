using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the formulas from the batch system, filtered by one or more Formula Category properties.
/// OnGetFormulaList
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllFormulasForFormulaCategory
    : AppCommandBase<GetAllFormulasForFormulaCategory, GetAllFormulasForFormulaCategory.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllFormulasForFormulaCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllFormulasForFormulaCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getAllFormulasForFormulaCategoryArgs">
        /// Formula Category data used to retrieve the formulas from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell returning the required information. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetAllFormulaForFormulaCategoryArgs getAllFormulasForFormulaCategoryArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getAllFormulasForFormulaCategoryArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getAllFormulasForFormulaCategoryArgs = getAllFormulasForFormulaCategoryArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Formula Category data used to retrieve the formulas from the batch system.
        /// </summary>
        public GetAllFormulaForFormulaCategoryArgs getAllFormulasForFormulaCategoryArgs { get; }

        /// <summary>
        /// The name of the process cell returning the required information. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
