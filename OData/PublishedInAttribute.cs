namespace Opcenter.Sdk;

/// <summary>
/// Limits a shared entity property to the Apps that publish it.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
internal sealed class PublishedInAttribute : Attribute
{
    private readonly string[] _apps;

    public PublishedInAttribute(params string[] apps) => _apps = apps;

    internal bool Supports(string app) => Array.IndexOf(_apps, app) >= 0;
}
