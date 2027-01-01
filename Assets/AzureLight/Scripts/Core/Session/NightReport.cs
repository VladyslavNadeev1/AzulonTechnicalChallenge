using System.Collections.Generic;

namespace AzureLight.Core
{
    public sealed class NightReport
    {
        public int Night { get; }

        public int Radiance { get; }

        public int RelicEmbers { get; }

        public IShip Ship { get; }

        public bool ShipGuided { get; }

        public IReadOnlyList<IWater> RevealedWaters { get; }

        public bool DawnBroke { get; }

        public int ShipEmbers => ShipGuided ? Ship.Reward : 0;

        public int TotalEmbers => Radiance + RelicEmbers + ShipEmbers;

        public NightReport(
            int night,
            int radiance,
            int relicEmbers,
            IShip ship,
            bool shipGuided,
            IReadOnlyList<IWater> revealedWaters,
            bool dawnBroke)
        {
            Night = night;
            Radiance = radiance;
            RelicEmbers = relicEmbers;
            Ship = ship;
            ShipGuided = shipGuided;
            RevealedWaters = revealedWaters;
            DawnBroke = dawnBroke;
        }
    }
}
