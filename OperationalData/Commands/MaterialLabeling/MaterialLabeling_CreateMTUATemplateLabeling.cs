namespace Opcenter.Sdk.OperationalData.Commands.MaterialLabeling;

/// <summary>
/// Gets the MaterialTrackingUnitAggregateTemplate from the given Nid then it adds a
/// MaterialTrackingUnitAggregateTemplateLabling Facet and sets the LabelTemplateNId Property accordingly.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public sealed class MaterialLabeling_CreateMTUATemplateLabeling
    : AppCommandBase<MaterialLabeling_CreateMTUATemplateLabeling, MaterialLabeling_CreateMTUATemplateLabeling.Request, MaterialLabeling_CreateMTUATemplateLabeling.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialLabeling_CreateMTUATemplateLabeling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialLabeling_CreateMTUATemplateLabeling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelTemplateNId">
        /// The natural identifier of the Label Template. Maximum length: 255
        /// </param>
        /// <param name="mTUATemplateNId">
        /// The natural identifier of the newly created MaterialTrackingUnitAggregateTemplate. Maximum length:
        /// 255
        /// </param>
        public Request(string labelTemplateNId, string mTUATemplateNId)
        {
            ArgumentNullException.ThrowIfNull(labelTemplateNId);
            ArgumentNullException.ThrowIfNull(mTUATemplateNId);

            LabelTemplateNId = labelTemplateNId;
            MTUATemplateNId = mTUATemplateNId;
        }

        /// <summary>
        /// The natural identifier of the Label Template. Maximum length: 255
        /// </summary>
        public string LabelTemplateNId { get; }

        /// <summary>
        /// The natural identifier of the newly created MaterialTrackingUnitAggregateTemplate. Maximum length:
        /// 255
        /// </summary>
        public string MTUATemplateNId { get; }
    }

    /// <summary>
    /// The result returned by MaterialLabeling_CreateMTUATemplateLabeling.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the newly created MaterialTrackingUnitAggregateTemplateLabeling
        /// facet.
        /// </summary>
        public Guid? MTUATemplateID { get; init; }
    }
}
