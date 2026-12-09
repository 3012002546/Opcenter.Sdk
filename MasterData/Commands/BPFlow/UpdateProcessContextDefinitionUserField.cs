using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates a Process Context Defintion User Field.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateProcessContextDefinitionUserField
    : AppCommandBase<UpdateProcessContextDefinitionUserField, UpdateProcessContextDefinitionUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessContextDefinitionUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessContextDefinitionUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Context Defintion User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Context Defintion User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Process Context Defintion User Field. Maximum length: 255
        /// </summary>
        public string? UserFieldValue { get; init; }

        /// <summary>
        /// The type of the Process Context Defintion User Field.
        /// </summary>
        public SupportedTypes? UserFieldType { get; init; }
    }
}
