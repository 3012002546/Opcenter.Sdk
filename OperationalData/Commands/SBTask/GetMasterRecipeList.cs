using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the Master Recipes from the control system, filtered by one or more properties of a Master
/// Recipe. Data can be retrieved by catching the OnGetMasterRecipeList event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetMasterRecipeList
    : AppCommandBase<GetMasterRecipeList, GetMasterRecipeList.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMasterRecipeList(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMasterRecipeList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the Process Cell the Master Recipe is assigned to. Maximum length: 255
        /// </param>
        public Request(string pCellName)
        {
            ArgumentNullException.ThrowIfNull(pCellName);

            PCellName = pCellName;
        }

        /// <summary>
        /// Master Recipe data used to retrieve all the Master Recipes from the batch system
        /// </summary>
        public GetMasterRecipeListArgs? getMasterRecipeListArgs { get; init; }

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
