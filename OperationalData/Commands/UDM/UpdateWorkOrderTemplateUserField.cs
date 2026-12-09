using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Updates a Work Order Template User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateWorkOrderTemplateUserField
    : AppCommandBase<UpdateWorkOrderTemplateUserField, UpdateWorkOrderTemplateUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderTemplateUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderTemplateUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Template User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Template User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The type of the Work Order Template User Field.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }

        /// <summary>
        /// The value of the Work Order Template User Field. Maximum length: 512
        /// </summary>
        public string? UserFieldValue { get; init; }
    }
}
