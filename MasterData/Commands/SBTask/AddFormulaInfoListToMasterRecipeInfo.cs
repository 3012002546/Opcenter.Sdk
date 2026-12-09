using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// (For internal use only) Adds a list of Formula information records to a selected Master Recipe information
/// record.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class AddFormulaInfoListToMasterRecipeInfo
    : AppCommandBase<AddFormulaInfoListToMasterRecipeInfo, AddFormulaInfoListToMasterRecipeInfo.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddFormulaInfoListToMasterRecipeInfo(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddFormulaInfoListToMasterRecipeInfo.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="masterRecipeInfo">
        /// The set of properties contained in a Master Recipe record.
        /// </param>
        /// <param name="formulaInfoList">
        /// The set of properties which identifies a list of Formula records.
        /// </param>
        public Request(
            Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.BatchHeaderInforParameter masterRecipeInfo,
            List<Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts.BatchHeaderInforParameter> formulaInfoList)
        {
            ArgumentNullException.ThrowIfNull(masterRecipeInfo);
            ArgumentNullException.ThrowIfNull(formulaInfoList);

            MasterRecipeInfo = masterRecipeInfo;
            FormulaInfoList = formulaInfoList;
        }

        /// <summary>
        /// The set of properties contained in a Master Recipe record.
        /// </summary>
        public BatchHeaderInforParameter MasterRecipeInfo { get; }

        /// <summary>
        /// The set of properties which identifies a list of Formula records.
        /// </summary>
        public List<BatchHeaderInforParameter> FormulaInfoList { get; }
    }
}
