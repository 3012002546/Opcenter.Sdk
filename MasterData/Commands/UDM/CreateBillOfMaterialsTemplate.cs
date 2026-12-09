namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Creates a Bill of Materials Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class CreateBillOfMaterialsTemplate
    : AppCommandBase<CreateBillOfMaterialsTemplate, CreateBillOfMaterialsTemplate.Request, CreateBillOfMaterialsTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBillOfMaterialsTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBillOfMaterialsTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Bill of Materials Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Bill of Materials Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Bill of Materials Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Bill of Materials Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Indicates if the Bill of Materials Template is set as default.
        /// </summary>
        public bool? IsDefault { get; init; }
    }

    /// <summary>
    /// The result returned by CreateBillOfMaterialsTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Bill of Materials Template.
        /// </summary>
        public Guid? BillOfMaterialsTemplateId { get; init; }
    }
}
