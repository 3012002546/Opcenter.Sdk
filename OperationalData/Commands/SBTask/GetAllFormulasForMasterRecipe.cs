using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the formulas from the batch system, filtered by one or more Master Recipe properties.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllFormulasForMasterRecipe
    : AppCommandBase<GetAllFormulasForMasterRecipe, GetAllFormulasForMasterRecipe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllFormulasForMasterRecipe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllFormulasForMasterRecipe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getAllFormulasForMasterRecipeArgs">
        /// Master Recipe data used to retrieve the formulas from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Master Recipe is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetAllFormulasForMasterRecipeArgs getAllFormulasForMasterRecipeArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getAllFormulasForMasterRecipeArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getAllFormulasForMasterRecipeArgs = getAllFormulasForMasterRecipeArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Master Recipe data used to retrieve the formulas from the batch system.
        /// </summary>
        public GetAllFormulasForMasterRecipeArgs getAllFormulasForMasterRecipeArgs { get; }

        /// <summary>
        /// The name of the Process Cell the Master Recipe is assigned to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
