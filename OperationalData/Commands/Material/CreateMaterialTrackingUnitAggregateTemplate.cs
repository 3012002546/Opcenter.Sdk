namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Creates a Material Tracking Unit Aggregate Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTrackingUnitAggregateTemplate
    : AppCommandBase<CreateMaterialTrackingUnitAggregateTemplate, CreateMaterialTrackingUnitAggregateTemplate.Request, CreateMaterialTrackingUnitAggregateTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTrackingUnitAggregateTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTrackingUnitAggregateTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Material Tracking Unit Aggregate Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Material Tracking Unit Aggregate Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Material Tracking Unit Aggregate Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Tracking Unit Aggregate Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the
        /// Material Tracking Unit created by the template, is based. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// Indicates if the Material Tracking Unit Aggregate Template is set as Default.
        /// </summary>
        public bool? IsDefault { get; init; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? Properties { get; init; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTrackingUnitAggregateTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate Template created.
        /// </summary>
        public Guid? MaterialTrackingUnitAggregateTemplateId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Material Tracking Unit Aggregate Template
        /// Properties.
        /// </summary>
        public List<Guid>? PropertyIds { get; init; }
    }
}
