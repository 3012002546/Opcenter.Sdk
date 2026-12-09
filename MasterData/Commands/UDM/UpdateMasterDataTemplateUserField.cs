using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Updates a Master Data Template User Field. In the runtime user interface the User Field is named Property.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateMasterDataTemplateUserField
    : AppCommandBase<UpdateMasterDataTemplateUserField, UpdateMasterDataTemplateUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMasterDataTemplateUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMasterDataTemplateUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Master Data Template User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Master Data Template User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Master Data Template User Field.
        /// </summary>
        public string? UserFieldValue { get; init; }

        /// <summary>
        /// The type of the Master Data Template User Field.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }
    }
}
