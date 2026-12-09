using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Retrieves the list of all Header Parameters for a specific Formula. The command may trace the following
/// errors/warnings:
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class ReadFormulaHeaderParameters
    : AppCommandBase<ReadFormulaHeaderParameters, ReadFormulaHeaderParameters.Request, ReadFormulaHeaderParameters.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ReadFormulaHeaderParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ReadFormulaHeaderParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="pCellName">
        /// The name of the PCell. Maximum length: 255
        /// </param>
        /// <param name="getFormulaHeaderParametersArgs">
        /// The request filtering properties.
        /// </param>
        public Request(
            string pCellName,
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.GetFormulaHeaderParametersArgs getFormulaHeaderParametersArgs)
        {
            ArgumentNullException.ThrowIfNull(pCellName);
            ArgumentNullException.ThrowIfNull(getFormulaHeaderParametersArgs);

            PCellName = pCellName;
            this.getFormulaHeaderParametersArgs = getFormulaHeaderParametersArgs;
        }

        /// <summary>
        /// The name of the PCell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// The request filtering properties.
        /// </summary>
        public GetFormulaHeaderParametersArgs getFormulaHeaderParametersArgs { get; }
    }

    /// <summary>
    /// The result returned by ReadFormulaHeaderParameters.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of Formula Header Parameters.
        /// </summary>
        public List<ParameterGet>? Parameters { get; init; }
    }
}
