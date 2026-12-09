namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Updates the value of one or more properties of an InteroperabilityData entity.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class UpdateInteroperabilityDataProperties
    : AppCommandBase<UpdateInteroperabilityDataProperties, UpdateInteroperabilityDataProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateInteroperabilityDataProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateInteroperabilityDataProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the InteroperabilityData entity.
        /// </param>
        /// <param name="properties">
        /// The list of Properties to be updated.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> properties)
        {
            ArgumentNullException.ThrowIfNull(properties);

            Id = id;
            Properties = properties;
        }

        /// <summary>
        /// The primary key identifier of the InteroperabilityData entity.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The list of Properties to be updated.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> Properties { get; }
    }
}
