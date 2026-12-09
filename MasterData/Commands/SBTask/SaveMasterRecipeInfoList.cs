namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// (For internal use only) Creates/Updates a list of Master Recipe Information records.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class SaveMasterRecipeInfoList
    : AppCommandBase<SaveMasterRecipeInfoList, SaveMasterRecipeInfoList.Request, SaveMasterRecipeInfoList.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SaveMasterRecipeInfoList(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SaveMasterRecipeInfoList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        /// <param name="data">
        /// The content to be saved. Maximum length: 2147483647
        /// </param>
        public Request(string pCellName, byte[] data)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(data);

            PCellName = pCellName;
            Data = data;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The content to be saved. Maximum length: 2147483647
        /// </summary>
        public byte[] Data { get; }
    }

    /// <summary>
    /// The result returned by SaveMasterRecipeInfoList.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of records identifier.
        /// </summary>
        public List<Guid>? IdList { get; init; }
    }
}
