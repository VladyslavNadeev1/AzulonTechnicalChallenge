using System.Linq;
using AzureLight.Content;
using AzureLight.Core;
using NUnit.Framework;
using UnityEditor;

namespace AzureLight.Tests
{
    public sealed class BalanceTests
    {
        private const int NightLimit = 30;

        private GameCatalog _catalog;

        [OneTimeSetUp]
        public void LoadCatalog()
        {
            var guid = AssetDatabase.FindAssets($"t:{nameof(GameCatalog)}").Single();
            _catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>(AssetDatabase.GUIDToAssetPath(guid));
        }

        [Test]
        public void SimpleStrategyReachesDawnAtAComfortablePace([Range(1, 8)] int seed)
        {
            using var session = new GameSession(_catalog, new SeededRandomSource(seed));
            var nights = 0;
            while (!session.DawnBroke && nights < NightLimit)
            {
                BuyEverythingAffordable(session);
                ArrangeBrightestLantern(session);
                session.LightBeam();
                nights++;
            }

            TestContext.WriteLine($"Dawn after {nights} nights with {session.Satchel.Count} relics");
            Assert.That(session.DawnBroke, Is.True);
            Assert.That(nights, Is.InRange(7, 14));
        }

        private static void BuyEverythingAffordable(GameSession session)
        {
            foreach (var relic in session.Shore.Relics.Reverse())
            {
                session.Shore.Salvage(relic);
            }
        }

        private static void ArrangeBrightestLantern(GameSession session)
        {
            var improved = true;
            while (improved)
            {
                improved = false;
                foreach (var relic in session.Satchel.Relics)
                {
                    for (var socket = 0; socket < session.Lantern.SocketCount; socket++)
                    {
                        improved |= TryImprove(session, relic, socket);
                    }
                }
            }
        }

        private static bool TryImprove(GameSession session, IRelic relic, int socket)
        {
            var lantern = session.Lantern;
            var radiance = session.Beam.Radiance;
            var occupant = lantern.RelicAt(socket);
            var origin = lantern.SocketOf(relic);
            if (origin == socket)
            {
                return false;
            }

            session.PlaceRelic(relic, socket);
            if (session.Beam.Radiance > radiance)
            {
                return true;
            }

            if (origin != Lantern.NoSocket)
            {
                session.PlaceRelic(relic, origin);
            }
            else if (occupant != null)
            {
                session.PlaceRelic(occupant, socket);
            }
            else
            {
                lantern.Clear(socket);
            }

            return false;
        }
    }
}
