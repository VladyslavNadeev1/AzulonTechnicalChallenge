using System;

namespace AzureLight.Core
{
    public sealed class GameSession : IDisposable
    {
        public event Action Changed;

        public event Action<NightReport> NightEnded;

        private const int FirstNight = 1;

        private readonly IGameRules _rules;

        public int Night { get; private set; } = FirstNight;

        public EmberPurse Purse { get; }

        public Satchel Satchel { get; }

        public Horizon Horizon { get; }

        public Shore Shore { get; }

        public Lantern Lantern { get; }

        public Beam Beam { get; }

        public ShipLane ShipLane { get; }

        public int DawnRadiance => _rules.DawnRadiance;

        public bool DawnBroke => Horizon.Reach >= DawnRadiance;

        public bool CanLightBeam => Beam.Radiance > 0 && !DawnBroke;

        public GameSession(IGameRules rules, IRandomSource random)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Purse = new EmberPurse(rules.StartingEmbers);
            Satchel = new Satchel();
            Horizon = new Horizon(rules.Waters);
            Shore = new Shore(rules.Relics, Satchel, Purse, Horizon);
            Lantern = new Lantern(rules.SocketCount);
            Beam = new Beam(Lantern, Satchel);
            ShipLane = new ShipLane(rules.Ships, Horizon, random);
            ShipLane.CallNext();

            Purse.Changed += OnPurseChanged;
            Satchel.RelicAdded += OnRelicAdded;
            Lantern.Changed += OnLanternChanged;
        }

        public void Dispose()
        {
            Purse.Changed -= OnPurseChanged;
            Satchel.RelicAdded -= OnRelicAdded;
            Lantern.Changed -= OnLanternChanged;
        }

        public void PlaceRelic(IRelic relic, int socket)
        {
            if (!Satchel.Contains(relic))
            {
                throw new InvalidOperationException("Only relics from the satchel can be placed in the lantern.");
            }

            Lantern.Place(relic, socket);
        }

        public NightReport LightBeam()
        {
            if (!CanLightBeam)
            {
                throw new InvalidOperationException("The beam cannot be lit.");
            }

            var radiance = Beam.Radiance;
            var ship = ShipLane.Current;
            var shipGuided = ShipLane.IsGuidedBy(Lantern);
            var revealedWaters = Horizon.Extend(radiance);
            var report = new NightReport(
                Night, radiance, Beam.BonusEmbers, ship, shipGuided, revealedWaters, DawnBroke);

            Night++;
            ShipLane.CallNext();
            Purse.Earn(report.TotalEmbers);
            NightEnded?.Invoke(report);
            return report;
        }

        private void OnPurseChanged() => Changed?.Invoke();

        private void OnRelicAdded(IRelic relic)
        {
            Beam.Recalculate();
            Changed?.Invoke();
        }

        private void OnLanternChanged()
        {
            Beam.Recalculate();
            Changed?.Invoke();
        }
    }
}
