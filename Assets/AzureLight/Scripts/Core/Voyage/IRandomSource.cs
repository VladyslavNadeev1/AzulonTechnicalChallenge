namespace AzureLight.Core
{
    public interface IRandomSource
    {
        int Next(int exclusiveMax);
    }
}
