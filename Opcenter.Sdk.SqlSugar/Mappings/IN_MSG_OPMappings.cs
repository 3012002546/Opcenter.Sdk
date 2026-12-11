using Opcenter.Sdk.Librarys.IN_MSG_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class IN_MSG_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(MsgQueue)] = "dbo.MsgQueue_Siemens_O_1209500407",
        [typeof(MsgQueueDictionary)] = "dbo.MsgQueueDictionary__475594118",
        [typeof(OutMsgQueue)] = "dbo.OutMsgQueue_Siemens_177235352"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(MsgQueue), nameof(MsgQueue.MessageId))] = true,
            [(typeof(MsgQueue), nameof(MsgQueue.SourceInstance))] = true,
            [(typeof(MsgQueueDictionary), nameof(MsgQueueDictionary.NId))] = true,
            [(typeof(OutMsgQueue), nameof(OutMsgQueue.MessageId))] = true,
            [(typeof(OutMsgQueue), nameof(OutMsgQueue.SourceInstance))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(MsgQueue), nameof(MsgQueue.Dictionaries))] = ToChildren(
                nameof(MsgQueueDictionary.MsgQueue_Id),
                nameof(MsgQueueDictionary.MsgQueue_IsDeleted)),
            [(typeof(MsgQueueDictionary), nameof(MsgQueueDictionary.MsgQueue))] = ToParent(
                nameof(MsgQueueDictionary.MsgQueue_Id), nameof(MsgQueueDictionary.MsgQueue_IsDeleted))
        };
}
