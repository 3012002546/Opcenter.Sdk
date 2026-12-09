namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates one or more properties of a Material Tracking Unit Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTrackingUnitTemplate
    : AppCommandBase<UpdateMaterialTrackingUnitTemplate, UpdateMaterialTrackingUnitTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTrackingUnitTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTrackingUnitTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Template to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Template to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Material Tracking Unit Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Tracking Unit Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the
        /// Material Tracking Unit created by the template, is based. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }
    }
}
