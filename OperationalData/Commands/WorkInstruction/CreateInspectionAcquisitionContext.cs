namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Creates an Inspection Acquisition Context.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateInspectionAcquisitionContext
    : AppCommandBase<CreateInspectionAcquisitionContext, CreateInspectionAcquisitionContext.Request, CreateInspectionAcquisitionContext.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateInspectionAcquisitionContext(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateInspectionAcquisitionContext.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// Natural identifier of the related material. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// Revision of the related material. Maximum length: 255
        /// </param>
        /// <param name="equipmentNId">
        /// Natural identifier of the related equipment. Maximum length: 255
        /// </param>
        /// <param name="runtimeChrRepresentationNId">
        /// Natural identifier of the related Runtime Characteristic Representation. Maximum length: 255
        /// </param>
        public Request(
            string materialNId,
            string materialRevision,
            string equipmentNId,
            string runtimeChrRepresentationNId)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);
            ArgumentNullException.ThrowIfNull(equipmentNId);
            ArgumentNullException.ThrowIfNull(runtimeChrRepresentationNId);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
            EquipmentNId = equipmentNId;
            RuntimeChrRepresentationNId = runtimeChrRepresentationNId;
        }

        /// <summary>
        /// Natural identifier of the related material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// Revision of the related material. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }

        /// <summary>
        /// Natural identifier of the related equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// Natural identifier of the related Runtime Characteristic Representation. Maximum length: 255
        /// </summary>
        public string RuntimeChrRepresentationNId { get; }
    }

    /// <summary>
    /// The result returned by CreateInspectionAcquisitionContext.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Inspection Acquisition Context.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
