using System.Collections.Generic;

namespace AzureLight.Content
{
    public interface ICatalogEntry
    {
        bool IsComplete { get; }

        IReadOnlyList<string> FindMissingFields();
    }
}
