using Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Updates a Bill of Materials Item.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateBillOfMaterialsItem
    : AppCommandBase<UpdateBillOfMaterialsItem, UpdateBillOfMaterialsItem.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfMaterialsItem(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfMaterialsItem.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Item to be updated.
        /// </param>
        /// <param name="useBillOfMaterials">
        /// Indicates if the Material specified can be used as it is.
        /// </param>
        public Request(Guid id, global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkType useBillOfMaterials)
        {
            Id = id;
            UseBillOfMaterials = useBillOfMaterials;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Item to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Material related to the Bill of Materials Item. Maximum length:
        /// 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material related to the Bill of Materials Item. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The name assigned to the Bill of Materials Item. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Bill of Materials Item. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The quantity of the Bill of Materials Item.
        /// </summary>
        public QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The Alternative Type of the Bill of Materials Item.
        /// </summary>
        public AlternativeParameterType? Alternative { get; init; }

        /// <summary>
        /// The sequence number of the Bill of Materials Item.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The primary key identifier of the Material Group.
        /// </summary>
        public Guid? MaterialGroupId { get; init; }

        /// <summary>
        /// The natural key identifier of the Operation. Maximum length: 255
        /// </summary>
        public string? OperationNId { get; init; }

        /// <summary>
        /// The revision of the Operation. Maximum length: 128.
        /// </summary>
        public string? OperationRevision { get; init; }

        /// <summary>
        /// Indicates if the Material specified can be used as it is.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkType UseBillOfMaterials { get; }

        /// <summary>
        /// The natural key identifier of the Material Group NId related to the Bill of Materials Item.
        /// Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }
    }
}
