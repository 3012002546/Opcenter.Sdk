namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Adds a list of Properties to an InteroperabilityData entity.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class AddPropertiesToInteroperabilityData
    : AppCommandBase<AddPropertiesToInteroperabilityData, AddPropertiesToInteroperabilityData.Request, AddPropertiesToInteroperabilityData.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddPropertiesToInteroperabilityData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddPropertiesToInteroperabilityData.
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
        /// The list of properties that must be added.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> properties)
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
        /// The list of properties that must be added.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> Properties { get; }
    }

    /// <summary>
    /// The result returned by AddPropertiesToInteroperabilityData.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers assign to the InteroperabilityData properties that have been
        /// added.
        /// </summary>
        public List<Guid>? InteroperabilityDataPropertyIds { get; init; }
    }
}
