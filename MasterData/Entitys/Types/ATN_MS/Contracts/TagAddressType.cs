namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The type of the address used to specify an item in the address space.
/// </summary>
public enum TagAddressType
{
    /// <summary>
    /// The tag is reached by specifying its primary key identifier. For example, for OPC, the format of the
    /// string is: ns=NamespaceIndex;IdentifierType=Identifier.
    /// </summary>
    NodeId,

    /// <summary>
    /// A Browse Path is typically a sequence of Browse Names separated by / (slash). The Browse Name is a
    /// qualified name with the following structure: NamespaceIndex:String
    /// </summary>
    BrowsePath
}
