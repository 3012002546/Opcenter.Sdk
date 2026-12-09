using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// The command may return the following error codes, if some checks on input parameters fail:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkMasterV2
    : AppCommandBase<UpdateWorkMasterV2, UpdateWorkMasterV2.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkMasterV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkMasterV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Master that must be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Master that must be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Work Master. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Master. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Material Group the Material belongs to. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material. If EMPTY, the existing association with a Material is
        /// reset. Maximum length: 255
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
}
