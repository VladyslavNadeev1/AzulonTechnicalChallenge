using AzureLight.Core;

namespace AzureLight.Content
{
    public interface IConfigurableEffect : IRelicEffect
    {
        bool IsConfigured { get; }
    }
}
