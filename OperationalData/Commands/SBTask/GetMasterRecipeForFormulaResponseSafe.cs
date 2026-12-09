using Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Manages the GetAllMasterRecipeForFormulaAcknowledgeEventArgs events coming from SIMATIC IT BIL.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class GetMasterRecipeForFormulaResponseSafe
    : AppCommandBase<GetMasterRecipeForFormulaResponseSafe, GetMasterRecipeForFormulaResponseSafe.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetMasterRecipeForFormulaResponseSafe(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetMasterRecipeForFormulaResponseSafe.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="masterRecipeList">
        /// The data identifying the Master Recipe.
        /// </param>
        /// <param name="messageHeader">
        /// The data provided in Message Header.
        /// </param>
        /// <param name="xMLMessage">
        /// The XML message containing the data of the Master Recipe Formula. Maximum length: Max
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MasterRecipeGet> masterRecipeList,
            Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs messageHeader,
            string xMLMessage)
        {
            ArgumentNullException.ThrowIfNull(masterRecipeList);
            ArgumentNullException.ThrowIfNull(messageHeader);
            ArgumentNullException.ThrowIfNull(xMLMessage);

            MasterRecipeList = masterRecipeList;
            MessageHeader = messageHeader;
            XMLMessage = xMLMessage;
        }

        /// <summary>
        /// The data identifying the Master Recipe.
        /// </summary>
        public List<MasterRecipeGet> MasterRecipeList { get; }

        /// <summary>
        /// The data provided in Message Header.
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts.MessageHeaderEventArgs MessageHeader { get; }

        /// <summary>
        /// The XML message containing the data of the Master Recipe Formula. Maximum length: Max
        /// </summary>
        public string XMLMessage { get; }
    }
}
