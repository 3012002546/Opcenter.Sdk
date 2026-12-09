namespace Opcenter.Sdk.MasterData.ReadingFunctions.Equipment;

/// <summary>
/// Retrieves the list of state machines which is not associated with EquipmentType or EquipmentConfiguration
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class RF_GetStateMachineList
    : ReadingFunctionBase<RF_GetStateMachineList, RF_GetStateMachineList.Request, RF_GetStateMachineList.Response>
{
    private RF_GetStateMachineList()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetStateMachineList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The primary key identifier of Equipment Configuration State Machine.
        /// </summary>
        public Guid? EquipmentConfigurationStateMachineId { get; init; }

        /// <summary>
        /// The primary key identifier of Equipment Type State Machine.
        /// </summary>
        public Guid? EquipmentTypeStateMachineId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetStateMachineList.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of state machine. Maximum length: Max
        /// </summary>
        public string? StateMachineNId { get; init; }
    }
}
