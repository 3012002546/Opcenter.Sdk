namespace Opcenter.Sdk.ReferenceData.ReadingFunctions.Configuration;

/// <summary>
/// Retrieves the values and their details for a multivalue configuration key.
/// </summary>
[OpcenterApp(OpcenterApps.Configuration)]
public sealed class GetConfigurationKeyMultiValueList
    : ReadingFunctionBase<GetConfigurationKeyMultiValueList,
        GetConfigurationKeyMultiValueList.Request, GetConfigurationKeyMultiValueList.Response>
{
    private GetConfigurationKeyMultiValueList()
    {
    }

    /// <summary>
    /// Input parameters for the configuration key multivalue list.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates a request for the specified configuration key.
        /// </summary>
        /// <param name="configurationKeyId">
        /// The identifier of the configuration key.
        /// </param>
        public Request(Guid configurationKeyId)
        {
            ConfigurationKey_Id = configurationKeyId;
        }

        /// <summary>
        /// The identifier of the configuration key whose values are requested.
        /// </summary>
        public Guid ConfigurationKey_Id { get; }
    }

    /// <summary>
    /// One configuration key value returned by the Reading Function.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The data type of the value.
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// The identifier of the configuration key value.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The name of the configuration key value.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information about the configuration key value.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The value associated with the configuration key.
        /// </summary>
        public string? Val { get; init; }

        /// <summary>
        /// The natural identifier of the configuration key value.
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The time when the value was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time when the value was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// Indicates whether the value is system defined.
        /// </summary>
        public bool? IsSystemDefined { get; init; }
    }
}
