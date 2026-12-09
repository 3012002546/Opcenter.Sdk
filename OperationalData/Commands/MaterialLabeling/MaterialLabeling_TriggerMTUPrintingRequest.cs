namespace Opcenter.Sdk.OperationalData.Commands.MaterialLabeling;

/// <summary>
/// Triggers the MTUPrintingRequested event passing the MTU Id. No errors are returned. If successful, an
/// empty response is returned.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public sealed class MaterialLabeling_TriggerMTUPrintingRequest
    : AppCommandBase<MaterialLabeling_TriggerMTUPrintingRequest, MaterialLabeling_TriggerMTUPrintingRequest.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialLabeling_TriggerMTUPrintingRequest(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialLabeling_TriggerMTUPrintingRequest.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mtuID">
        /// The identifier of the MTU.
        /// </param>
        /// <param name="materialNId">
        /// The natural identifier of the Material. Maximum length: 255
        /// </param>
        /// <param name="equipmentNId">
        /// The natural identifier of the piece of Equipment. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The revision of the Material in the MaterialNId field. Maximum length: 255
        /// </param>
        public Request(Guid mtuID, string materialNId, string equipmentNId, string materialRevision)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(equipmentNId);
            ArgumentNullException.ThrowIfNull(materialRevision);

            MtuID = mtuID;
            MaterialNId = materialNId;
            EquipmentNId = equipmentNId;
            MaterialRevision = materialRevision;
        }

        /// <summary>
        /// The identifier of the MTU.
        /// </summary>
        public Guid MtuID { get; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The natural identifier of the piece of Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// The revision of the Material in the MaterialNId field. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }
    }
}
