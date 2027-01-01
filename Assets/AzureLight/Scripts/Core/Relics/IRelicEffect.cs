namespace AzureLight.Core
{
    public interface IRelicEffect
    {
        string Description { get; }

        void Apply(BeamContext context);
    }
}
