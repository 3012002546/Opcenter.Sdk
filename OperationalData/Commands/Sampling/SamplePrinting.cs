namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Fires the event for Sample Printing Requested.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class SamplePrinting
    : AppCommandBase<SamplePrinting, SamplePrinting.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SamplePrinting(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SamplePrinting.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleId">
        /// The primary key identifier of the Sample that will be printed.
        /// </param>
        /// <param name="equipmentNId">
        /// The natural key identifier of the Equipment the Sample belongs to. Maximum length: 255
        /// </param>
        /// <param name="materialNId">
        /// The natural key identifier of the Material the Sample belongs to. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The revision of the Material in the MaterialNId field. Maximum length: 255
        /// </param>
        public Request(Guid sampleId, string equipmentNId, string materialNId, string materialRevision)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);

            SampleId = sampleId;
            EquipmentNId = equipmentNId;
            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
        }

        /// <summary>
        /// The primary key identifier of the Sample that will be printed.
        /// </summary>
        public Guid SampleId { get; }

        /// <summary>
        /// The natural key identifier of the Equipment the Sample belongs to. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// The natural key identifier of the Material the Sample belongs to. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the Material in the MaterialNId field. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }
    }
}
