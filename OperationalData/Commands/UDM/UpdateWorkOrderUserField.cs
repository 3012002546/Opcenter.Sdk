namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Updates a Work Order User Field.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateWorkOrderUserField
    : AppCommandBase<UpdateWorkOrderUserField, UpdateWorkOrderUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Work Order User Field. Maximum length: 512
        /// </summary>
        public string? UserFieldValue { get; init; }
    }
}
