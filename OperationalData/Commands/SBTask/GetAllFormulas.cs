using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the formula defined in the control system. Data can be retrieved by catching the
/// OnGetFormulaList event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllFormulas
    : AppCommandBase<GetAllFormulas, GetAllFormulas.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllFormulas(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllFormulas.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the process cell returning the required information. Maximum length: 255
        /// </param>
        public Request(string pCellName)
        {
            ArgumentNullException.ThrowIfNull(pCellName);

            PCellName = pCellName;
        }

        /// <summary>
        /// Data used to retrieve the formulas from the batch system
        /// </summary>
        public GetAllFormulaArgs? getAllFormulaArgs { get; init; }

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
