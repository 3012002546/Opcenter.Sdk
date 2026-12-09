namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Retrieves all the Formula Categories defined in the control system. Data can be retrieved by catching the
/// OnGetFormulaCategoryList event.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetAllFormulaCategory
    : AppCommandBase<GetAllFormulaCategory, GetAllFormulaCategory.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetAllFormulaCategory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetAllFormulaCategory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the Process Cell returning the requested information. Maximum length: 255
        /// </param>
        public Request(string pCellName)
        {
            ArgumentNullException.ThrowIfNull(pCellName);

            PCellName = pCellName;
        }

        /// <summary>
        /// The name of the Process Cell returning the requested information. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The unique identifier of the message used to request the execution of an action to the control
        /// system. Maximum length: 255
        /// </summary>
        public string? MessageId { get; init; }
    }
}
