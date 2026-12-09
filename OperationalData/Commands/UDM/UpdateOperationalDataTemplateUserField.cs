using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Updates one or more properties of an Operational Data Template User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateOperationalDataTemplateUserField
    : AppCommandBase<UpdateOperationalDataTemplateUserField, UpdateOperationalDataTemplateUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOperationalDataTemplateUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOperationalDataTemplateUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operational Data Template User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operational Data Template User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The type of the Operational Data Template User Field.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }

        /// <summary>
        /// The value of the updated Operational Data Template User Field. Maximum length: 512
        /// </summary>
        public string? UserFieldValue { get; init; }
    }
}
