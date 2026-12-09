namespace Opcenter.Sdk.OperationalData.Commands.MaterialLabeling;

/// <summary>
/// Gets the facet of the selected Material Tracking Unit Aggregate and sets the LabelTemplateNId to the value
/// selected LabelTemplate. The Command checks: 1.If the MTUA exists, if not it returns the error -12002. 2.
/// If the MTUA is Frozen, it returns the error -12001.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public sealed class MaterialLabeling_UpdateMTUALabeling
    : AppCommandBase<MaterialLabeling_UpdateMTUALabeling, MaterialLabeling_UpdateMTUALabeling.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialLabeling_UpdateMTUALabeling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialLabeling_UpdateMTUALabeling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the MaterialTrackingUnitAggregate. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the MaterialTrackingUnitAggregate. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The natural identifier of the Label Template. Maximum length: 255
        /// </summary>
        public string? LabelTemplateNId { get; init; }
    }
}
