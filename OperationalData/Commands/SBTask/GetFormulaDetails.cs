using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves detailed properties of a formula. Data can be retrieved by catching the OnGetFormulaDetails
/// event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetFormulaDetails
    : AppCommandBase<GetFormulaDetails, GetFormulaDetails.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetFormulaDetails(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetFormulaDetails.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="getFormulaDetailsArgs">
        /// Formula data used to retrieve its detailed properties from the batch system.
        /// </param>
        /// <param name="pCellName">
        /// The name of the Process Cell the Formula is assigned to. Maximum length: 255
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.GetFormulaDetailsArgs getFormulaDetailsArgs,
            string pCellName)
        {
            ArgumentNullException.ThrowIfNull(getFormulaDetailsArgs);
            ArgumentNullException.ThrowIfNull(pCellName);

            this.getFormulaDetailsArgs = getFormulaDetailsArgs;
            PCellName = pCellName;
        }

        /// <summary>
        /// Formula data used to retrieve its detailed properties from the batch system.
        /// </summary>
        public GetFormulaDetailsArgs getFormulaDetailsArgs { get; }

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
