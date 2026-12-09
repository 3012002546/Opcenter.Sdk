namespace Opcenter.Sdk.OperationalData.Commands.PIOrder;

/// <summary>
/// Updates the value of the Order User Field. Verifies that the respective Order is not frozen. If frozen, it
/// raises the error 11202.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class UpdateOrderUserField
    : AppCommandBase<UpdateOrderUserField, UpdateOrderUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOrderUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOrderUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the User Field to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the User Field to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new value assigned to the User Field. Maximum length: 512
        /// </summary>
        public string? UserFieldValue { get; init; }
    }
}
