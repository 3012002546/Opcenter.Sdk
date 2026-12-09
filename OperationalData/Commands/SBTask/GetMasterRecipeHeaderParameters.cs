using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the header parameters of a Master Recipe from the batch system. Data can be retrieved by
/// catching the OnGetMasterRecipeHeaderParameters event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetMasterRecipeHeaderParameters
    : AppCommandBase<GetMasterRecipeHeaderParameters, GetMasterRecipeHeaderParameters.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMasterRecipeHeaderParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMasterRecipeHeaderParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getMasterRecipeHeaderParametersArgs">
        /// Master Recipe data used to retrieve its Header Parameters from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Formula is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetMasterRecipeHeaderParametersArgs getMasterRecipeHeaderParametersArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getMasterRecipeHeaderParametersArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getMasterRecipeHeaderParametersArgs = getMasterRecipeHeaderParametersArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Master Recipe data used to retrieve its Header Parameters from the batch system.
        /// </summary>
        public GetMasterRecipeHeaderParametersArgs getMasterRecipeHeaderParametersArgs { get; }

        /// <summary>
        /// The name of the Process Cell the Formula is assigned to. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
