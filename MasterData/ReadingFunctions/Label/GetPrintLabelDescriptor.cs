namespace Opcenter.Sdk.MasterData.ReadingFunctions.Label;

/// <summary>
/// Returns all Label Tags' Variable Names from the Label Type.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class GetPrintLabelDescriptor
    : ReadingFunctionBase<GetPrintLabelDescriptor, GetPrintLabelDescriptor.Request, GetPrintLabelDescriptor.Response>
{
    private GetPrintLabelDescriptor()
    {
    }

    /// <summary>
    /// Input parameters for GetPrintLabelDescriptor.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelTypeNId">
        /// The natural key identiifier of the Label Type. Maximum length: 255
        /// </param>
        public Request(string labelTypeNId)
        {
            ArgumentNullException.ThrowIfNull(labelTypeNId);

            LabelTypeNId = labelTypeNId;
        }

        /// <summary>
        /// The natural key identiifier of the Label Type. Maximum length: 255
        /// </summary>
        public string LabelTypeNId { get; }
    }

    /// <summary>
    /// One record returned by GetPrintLabelDescriptor.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Serialized object containing all Label Tags' Variable Names and their respective data type for the
        /// Label Type. Maximum length: 255
        /// </summary>
        public string? Descriptor { get; init; }
    }
}
