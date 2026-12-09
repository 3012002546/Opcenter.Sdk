using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// (For internal use only) Removes the Master Recipe Header Parameter information record given an existing
/// Master Recipe information record.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class RemoveMasterRecipeParameterInfoFromMasterRecipeInfo
    : AppCommandBase<RemoveMasterRecipeParameterInfoFromMasterRecipeInfo, RemoveMasterRecipeParameterInfoFromMasterRecipeInfo.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RemoveMasterRecipeParameterInfoFromMasterRecipeInfo(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RemoveMasterRecipeParameterInfoFromMasterRecipeInfo.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="header">
        /// The set of properties which identifies a Master Recipe record.
        /// </param>
        public Request(BatchHeaderInforParameter header)
        {
            ArgumentNullException.ThrowIfNull(header);

            Header = header;
        }

        /// <summary>
        /// The set of properties which identifies a Master Recipe record.
        /// </summary>
        public BatchHeaderInforParameter Header { get; }
    }
}
