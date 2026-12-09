using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Updates a Bill of Materials Template User Field. In the runtime user interface the User Field is named
/// Property. The error messages returned by the command may contain the word Property, referring to User
/// Field. The command may return the following error codes:
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateBillOfMaterialsTemplateUserField
    : AppCommandBase<UpdateBillOfMaterialsTemplateUserField, UpdateBillOfMaterialsTemplateUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfMaterialsTemplateUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfMaterialsTemplateUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Template User Field to be updated.
        /// </param>
        /// <param name="userFieldValue">
        /// The value of the User Field of the Bill of Materials Template. Maximum length: 512
        /// </param>
        public Request(Guid id, string userFieldValue)
        {
            ArgumentNullException.ThrowIfNull(userFieldValue);

            Id = id;
            UserFieldValue = userFieldValue;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Template User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The type of the User Field of the Bill of Materials Template.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }

        /// <summary>
        /// The value of the User Field of the Bill of Materials Template. Maximum length: 512
        /// </summary>
        public string UserFieldValue { get; }
    }
}
