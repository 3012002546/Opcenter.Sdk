using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// (For internal use only) Deletes an existing Formula Info record.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class DeleteFormulaInfo
    : AppCommandBase<DeleteFormulaInfo, DeleteFormulaInfo.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteFormulaInfo(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteFormulaInfo.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="header">
        /// The set of properties which identify a Formula record.
        /// </param>
        public Request(BatchHeaderInforParameter header)
        {
            ArgumentNullException.ThrowIfNull(header);

            Header = header;
        }

        /// <summary>
        /// The set of properties which identify a Formula record.
        /// </summary>
        public BatchHeaderInforParameter Header { get; }
    }
}
