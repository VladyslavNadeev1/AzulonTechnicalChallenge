using AzureLight.Content;
using AzureLight.Core;

namespace AzureLight.Presentation
{
    public static class DefinitionExtensions
    {
        public static RelicDefinition AsDefinition(this IRelic relic) => (RelicDefinition)relic;

        public static ShipDefinition AsDefinition(this IShip ship) => (ShipDefinition)ship;
    }
}
