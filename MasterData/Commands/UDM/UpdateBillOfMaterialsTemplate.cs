namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Updates a Bill of Materials Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateBillOfMaterialsTemplate
    : AppCommandBase<UpdateBillOfMaterialsTemplate, UpdateBillOfMaterialsTemplate.Request, UpdateBillOfMaterialsTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfMaterialsTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfMaterialsTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Template to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Template to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Bill of Materials Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Bill of Materials Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of the Bill of Materials Template User Fields to be added.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts.UserFieldParameterType>? UserFields { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateBillOfMaterialsTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Bill of Materials Template User Fields.
        /// </summary>
        public List<Guid>? UserFieldIds { get; init; }
    }
}
