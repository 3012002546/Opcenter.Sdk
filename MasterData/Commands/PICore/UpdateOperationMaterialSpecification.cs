namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates one or more properties of an Operation Material Specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateOperationMaterialSpecification
    : AppCommandBase<UpdateOperationMaterialSpecification, UpdateOperationMaterialSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOperationMaterialSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOperationMaterialSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation Material Specification that has to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation Material Specification that has to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The quantity of Material.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// Specifies in what order the Material will be used.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The Unit of Measure used to express the Material quantity. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// You can use this property to classify Material depending on how it is used during the execution of
        /// a Work Order Operation, for example as consumed or produced. No predefined values are provided.
        /// Maximum length: 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// Specifies how the Material will be used during the execution of a Work Order Operation. For
        /// example, the Material could represent either the contribution or the result of the Work Order
        /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
        /// Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// TRUE if the quantity assigned to the material specification can not be scaled. FALSE otherwise.
        /// </summary>
        public bool? FixedQuantity { get; init; }

        /// <summary>
        /// This field is used to indicate Materials related to each other. Maximum length: Max
        /// </summary>
        public string? SpecificationTag { get; init; }
    }
}
