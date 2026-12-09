using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.Task;

/// <summary>
/// Updates a Task Context Defintion User Field.
/// </summary>
[OpcenterApp(OpcenterApps.Task)]
public sealed class UpdateTaskContextDefinitionUserField
    : AppCommandBase<UpdateTaskContextDefinitionUserField, UpdateTaskContextDefinitionUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateTaskContextDefinitionUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateTaskContextDefinitionUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Context Definition User Field.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Context Definition User Field.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value assigned to the User Field. Maximum length: 255
        /// </summary>
        public string? UserFieldValue { get; init; }

        /// <summary>
        /// The type of the User Field.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }
    }
}
