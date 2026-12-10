using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.Sampling_OP.Entities;

/// <summary>
/// Defines the test results of the Sample (MTU) recieved from an external system, such as whether the test
/// has passed or failed.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public class SampleResult : Entity<SampleResult>
{
    /// <summary>
    /// The Sample Result received from an external system. The result can be a string with a value specific
    /// to the test.
    /// </summary>
    public string? Result { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public Sample? Sample { get; set; }

    /// <summary>
    /// Indicates if Sample requires a Reanalysis. A True value indicates the Sample must be reanalysed.
    /// </summary>
    public bool? Reanalysis { get; set; }

    /// <summary>
    /// The date defined by Opcenter Laboratory as end of execution for a Sample . Maximum length: 255
    /// </summary>
    public string? ExecutionEndDate { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Sample.
    /// </summary>
    public Guid? Sample_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related Sample used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? Sample_IsDeleted { get; set; }
}
