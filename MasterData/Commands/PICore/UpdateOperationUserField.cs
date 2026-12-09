using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates an Operation User Field.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateOperationUserField
    : AppCommandBase<UpdateOperationUserField, UpdateOperationUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOperationUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOperationUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The type of the Operation User Field.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }

        /// <summary>
        /// The value of the Operation User Field. Maximum length: 512
        /// </summary>
        public string? UserFieldValue { get; init; }
    }
}
