using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// (For internal use only) Creates/Updates the Formula Header Parameter information record given an existing
/// Formula information record.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class SetFormulaParameterinfoToFormulaInfo
    : AppCommandBase<SetFormulaParameterinfoToFormulaInfo, SetFormulaParameterinfoToFormulaInfo.Request, SetFormulaParameterinfoToFormulaInfo.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetFormulaParameterinfoToFormulaInfo(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetFormulaParameterinfoToFormulaInfo.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="header">
        /// The set of properties which identifies a Formula record.
        /// </param>
        /// <param name="data">
        /// The content to be saved. Maximum length: 2147483647
        /// </param>
        public Request(BatchHeaderInforParameter header, byte[] data)
        {
            ArgumentNullException.ThrowIfNull(header);
            ArgumentNullException.ThrowIfNull(data);

            Header = header;
            Data = data;
        }

        /// <summary>
        /// The set of properties which identifies a Formula record.
        /// </summary>
        public BatchHeaderInforParameter Header { get; }

        /// <summary>
        /// The content to be saved. Maximum length: 2147483647
        /// </summary>
        public byte[] Data { get; }
    }

    /// <summary>
    /// The result returned by SetFormulaParameterinfoToFormulaInfo.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The record identifier.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
