using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the MES relevant information of all Header Parameter for a specified Master Recipe with a
/// specified Version.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadMasterRecipeHeaderParametersMinimal
    : AppCommandBase<ReadMasterRecipeHeaderParametersMinimal, ReadMasterRecipeHeaderParametersMinimal.Request, ReadMasterRecipeHeaderParametersMinimal.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadMasterRecipeHeaderParametersMinimal(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadMasterRecipeHeaderParametersMinimal.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        /// <param name="getMasterRecipeHeaderParametersArgs">
        /// The request filtering properties.
        /// </param>
        public Request(
            string pCellName,
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.GetMasterRecipeHeaderParametersArgs getMasterRecipeHeaderParametersArgs)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(getMasterRecipeHeaderParametersArgs);

            PCellName = pCellName;
            this.getMasterRecipeHeaderParametersArgs = getMasterRecipeHeaderParametersArgs;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetMasterRecipeHeaderParametersArgs getMasterRecipeHeaderParametersArgs { get; }
    }

    /// <summary>
    /// The result returned by ReadMasterRecipeHeaderParametersMinimal.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Master Recipe Header Parameters data relevant for MES.
        /// </summary>
        public List<BatchTaskDefinitionParameter>? Parameters { get; init; }
    }
}
