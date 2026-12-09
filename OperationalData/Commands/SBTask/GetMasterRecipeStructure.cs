using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves the structure of a master recipe. Data can be retrieved by catching the
/// OnGetMasterRecipeStructure event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetMasterRecipeStructure
    : AppCommandBase<GetMasterRecipeStructure, GetMasterRecipeStructure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMasterRecipeStructure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMasterRecipeStructure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getMasterRecipeStructureArgs">
        /// Master Recipe data used to retrieve its structure from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Master Recipe is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetMasterRecipeStructureArgs getMasterRecipeStructureArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getMasterRecipeStructureArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getMasterRecipeStructureArgs = getMasterRecipeStructureArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Master Recipe data used to retrieve its structure from the batch system.
        /// </summary>
        public GetMasterRecipeStructureArgs getMasterRecipeStructureArgs { get; }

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
