using Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Updates a Bill of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateBillOfMaterials
    : AppCommandBase<UpdateBillOfMaterials, UpdateBillOfMaterials.Request, UpdateBillOfMaterials.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfMaterials(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfMaterials.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Bill of Materials. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Bill of Materials. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The reference quantity of the Bill of Materials.
        /// </summary>
        public QuantityParameterType? ReferenceQuantity { get; init; }

        /// <summary>
        /// List of the Bill of Materials Items to be added to the Bill of Materials.
        /// </summary>
        public List<ReferenceBillOfMaterialsItemParameterType>? BillOfMaterialsItems { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateBillOfMaterials.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Bill of Materials Items.
        /// </summary>
        public List<Guid>? BillOfMaterialsItemIds { get; init; }
    }
}
