namespace Opcenter.Sdk.ReferenceData.ReadingFunctions.Configuration;

/// <summary>
/// Retrieves the configuration keys and their details for a configuration domain.
/// </summary>
[OpcenterApp(OpcenterApps.Configuration)]
public sealed class GetConfigurationKeyList
    : ReadingFunctionBase<GetConfigurationKeyList, GetConfigurationKeyList.Request, GetConfigurationKeyList.Response>
{
    private GetConfigurationKeyList()
    {
    }

    /// <summary>
    /// Input parameters for the configuration key list.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates a request for the specified configuration domain.
        /// </summary>
        /// <param name="configurationAppDomainId">
        /// The identifier of the configuration domain.
        /// </param>
        public Request(Guid configurationAppDomainId)
        {
            ConfigurationAppDomain_Id = configurationAppDomainId;
        }

        /// <summary>
        /// The identifier of the configuration domain whose keys are requested.
        /// </summary>
        public Guid ConfigurationAppDomain_Id { get; }
    }

    /// <summary>
    /// One configuration key returned by the Reading Function.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The data type of the value.
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// The value of the configuration key.
        /// </summary>
        public string? Val { get; init; }

        /// <summary>
        /// The natural identifier of the configuration key.
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// Indicates whether the configuration key is protected.
        /// </summary>
        public bool? IsProtected { get; init; }

        /// <summary>
        /// Indicates whether the configuration key can contain multiple values.
        /// </summary>
        public bool? IsMultiValue { get; init; }

        /// <summary>
        /// The name of the configuration key.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information about the configuration key.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The identifier of the configuration key.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The time when the configuration key was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time when the configuration key was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// The category of the configuration key.
        /// </summary>
        public string? Category { get; init; }

        /// <summary>
        /// Indicates whether the configuration key is system defined.
        /// </summary>
        public bool? IsSystemDefined { get; init; }
    }
}
