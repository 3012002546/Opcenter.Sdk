using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// (For internal use only) Updates a Formula information record with any of the following details: Name,
/// Version, Current Status.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class UpdateFormulaInfo
    : AppCommandBase<UpdateFormulaInfo, UpdateFormulaInfo.Request, UpdateFormulaInfo.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateFormulaInfo(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateFormulaInfo.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="header">
        /// The set of properties which identifies a Formula record.
        /// </param>
        public Request(BatchHeaderInforParameter header)
        {
            ArgumentNullException.ThrowIfNull(header);

            Header = header;
        }

        /// <summary>
        /// The set of properties which identifies a Formula record.
        /// </summary>
        public BatchHeaderInforParameter Header { get; }

        /// <summary>
        /// The Formula new name. Maximum length: 255
        /// </summary>
        public string? NewName { get; init; }

        /// <summary>
        /// The Formula new version. Maximum length: 255
        /// </summary>
        public string? NewVersion { get; init; }

        /// <summary>
        /// The Formula new current status. Maximum length: 255
        /// </summary>
        public string? NewCurrentStatus { get; init; }

        /// <summary>
        /// The Formula new current extended status. Maximum length: 255
        /// </summary>
        public string? NewCurrentStatusExtended { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateFormulaInfo.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The record identifier.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
