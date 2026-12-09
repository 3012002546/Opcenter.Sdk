using Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PIInteroperability;

/// <summary>
/// Creates a Work Master data including Parameters and Work Master Operations. Each Work Master Operation can
/// include Parameter Specifications, Material Specifications, Equipment Specifications and Process
/// Definitions. If a Work Master, with the same NId and Revision, already exists, the Work Master is updated
/// (parameters and operations are deleted and recreated), if not locked. If a Work Master, with the same NId
/// and different Revision, already exists, a new Work Master Revision is created.. After the Work Master
/// creation, the command raises the FullWorkMasterCreated event.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class IOCreateWorkMaster
    : AppCommandBase<IOCreateWorkMaster, IOCreateWorkMaster.Request, IOCreateWorkMaster.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IOCreateWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IOCreateWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMaster">
        /// Work Master data including Parameters and Work Master Operations.
        /// </param>
        public Request(WorkMasterParameterType workMaster)
        {
            ArgumentNullException.ThrowIfNull(workMaster);

            WorkMaster = workMaster;
        }

        /// <summary>
        /// Work Master data including Parameters and Work Master Operations.
        /// </summary>
        public WorkMasterParameterType WorkMaster { get; }

        /// <summary>
        /// List of Data Segregation Tags to be added to the WorkMaster.
        /// </summary>
        public List<string>? DataSegregationTags { get; init; }

        /// <summary>
        /// WorkMaster structure in B2MML format. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }
    }

    /// <summary>
    /// The result returned by IOCreateWorkMaster.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Logical identifier of the created Work Master.
        /// </summary>
        public Guid? WorkMasterId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Master. Maximum length: 255
        /// </summary>
        public string? WorkMasterNId { get; init; }

        /// <summary>
        /// The revision of the Work Master. Maximum length: 128.
        /// </summary>
        public string WorkMasterRevision { get; init; } = string.Empty;
    }
}
