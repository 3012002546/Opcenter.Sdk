using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves the header parameters of a formula from batch system. Data can be retrieved by catching the
/// OnGetFormulaHeaderParameters event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetFormulaHeaderParameters
    : AppCommandBase<GetFormulaHeaderParameters, GetFormulaHeaderParameters.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetFormulaHeaderParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetFormulaHeaderParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getFormulaHeaderParametersArgs">
        /// Formula Header data used to retrieve its detailed properties from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Formula is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetFormulaHeaderParametersArgs getFormulaHeaderParametersArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getFormulaHeaderParametersArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getFormulaHeaderParametersArgs = getFormulaHeaderParametersArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Formula Header data used to retrieve its detailed properties from the batch system.
        /// </summary>
        public GetFormulaHeaderParametersArgs getFormulaHeaderParametersArgs { get; }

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
