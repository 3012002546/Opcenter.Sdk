namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Sets the specified Equipment Type as default template for the creation of the Equipment Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SetEquipmentTypeAsDefault
    : AppCommandBase<SetEquipmentTypeAsDefault, SetEquipmentTypeAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetEquipmentTypeAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetEquipmentTypeAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Type that has to be used as template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type that has to be used as template.
        /// </summary>
        public Guid Id { get; }
    }
}
