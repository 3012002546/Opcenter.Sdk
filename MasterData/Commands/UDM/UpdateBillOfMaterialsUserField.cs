namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Updates a Bill of Materials User Field. In the runtime user interface the User Field is named Property.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateBillOfMaterialsUserField
    : AppCommandBase<UpdateBillOfMaterialsUserField, UpdateBillOfMaterialsUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfMaterialsUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfMaterialsUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of User Field of the Bill of Materials. Maximum length: 512
        /// </summary>
        public string? UserFieldValue { get; init; }
    }
}
