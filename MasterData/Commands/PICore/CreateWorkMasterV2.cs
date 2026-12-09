using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates a new Work Master. The command may return the following error codes, if some checks on input
/// parameters fail:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateWorkMasterV2
    : AppCommandBase<CreateWorkMasterV2, CreateWorkMasterV2.Request, CreateWorkMasterV2.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkMasterV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkMasterV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Work Master. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Work Master. Maximum length: 128.
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// The natural identifier of the Work Master. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Work Master. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Master. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The revision of the Work Master. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The natural identifier of the Material Group the Material belongs to. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. An empty field implies the use of the current revision of the
        /// Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of Material in terms of value and Unit of Measure.
        /// </summary>
        public QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// Type of activity. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// TRUE if you want the operations, added to the Work Master, to be, by default, available as
        /// Template. This means that the Work Master Operations, together with their specifications, can be
        /// added to another Work Master or, at runtime, to a Work Order even if it has not been generated
        /// starting from the Work Master you are currently configuring. FALSE otherwise.
        /// </summary>
        public bool? AvailableAsTemplate { get; init; }
    }

    /// <summary>
    /// The result returned by CreateWorkMasterV2.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the work master that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
