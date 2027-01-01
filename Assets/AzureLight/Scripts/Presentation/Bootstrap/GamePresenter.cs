using System;
using AzureLight.Content;
using AzureLight.Core;

namespace AzureLight.Presentation
{
    public sealed class GamePresenter : IDisposable
    {
        private readonly GameCatalog _catalog;
        private readonly GameSession _session;
        private readonly GameScreen _screen;
        private readonly SoundPlayer _sound;

        private NightReport _report;

        private bool IsNightEnding => _report != null;

        public GamePresenter(GameCatalog catalog, GameSession session, GameScreen screen, SoundPlayer sound)
        {
            _catalog = catalog;
            _session = session;
            _screen = screen;
            _sound = sound;

            _session.Changed += Refresh;
            _screen.Shore.SalvageRequested += OnSalvageRequested;
            _screen.Satchel.RelicHovered += _screen.Details.Show;
            _screen.Satchel.RelicClicked += OnRelicClicked;
            _screen.Lantern.RelicHovered += _screen.Details.Show;
            _screen.Lantern.RelicClicked += OnRelicClicked;
            _screen.Drag.DroppedOnSocket += OnRelicDroppedOnSocket;
            _screen.Drag.DroppedOutside += RemoveFromLantern;
            _screen.BeamButton.Clicked += OnBeamClicked;
            _screen.NightReport.Closed += OnNightReportClosed;
            Refresh();
        }

        public void Dispose()
        {
            _session.Changed -= Refresh;
            _screen.Shore.SalvageRequested -= OnSalvageRequested;
            _screen.Satchel.RelicHovered -= _screen.Details.Show;
            _screen.Satchel.RelicClicked -= OnRelicClicked;
            _screen.Lantern.RelicHovered -= _screen.Details.Show;
            _screen.Lantern.RelicClicked -= OnRelicClicked;
            _screen.Drag.DroppedOnSocket -= OnRelicDroppedOnSocket;
            _screen.Drag.DroppedOutside -= RemoveFromLantern;
            _screen.BeamButton.Clicked -= OnBeamClicked;
            _screen.NightReport.Closed -= OnNightReportClosed;
        }

        private void Refresh()
        {
            _screen.Sky.Refresh(_session);
            _screen.StatusBar.Refresh(_session);
            _screen.Ship.Refresh(_session);
            _screen.Shore.Refresh(_session);
            _screen.Lantern.Refresh(_session);
            _screen.Satchel.Refresh(_session);
            _screen.BeamButton.Refresh(_session);
        }

        private void OnSalvageRequested(RelicDefinition relic)
        {
            if (IsNightEnding)
            {
                return;
            }

            switch (_session.Shore.Salvage(relic))
            {
                case SalvageStatus.Available:
                    var slot = _screen.Satchel.SlotAt(_session.Satchel.Count - 1);
                    _screen.FlyingIcon.Fly(relic.Icon, _screen.Shore.IconOf(relic), slot);
                    _screen.Details.Show(relic);
                    _screen.Toasts.Show($"{relic.DisplayName} is now in your satchel", ToastTone.Good);
                    _sound.Play(_sound.Bank.Salvage);
                    break;
                case SalvageStatus.NotEnoughEmbers:
                    var missing = relic.Price - _session.Purse.Amount;
                    _screen.Shore.PlayRefusal(relic);
                    Refuse($"You need {missing} more embers for {relic.DisplayName}");
                    break;
            }
        }

        private void OnRelicClicked(RelicDefinition relic)
        {
            if (_session.Lantern.SocketOf(relic) != Lantern.NoSocket)
            {
                RemoveFromLantern(relic);
                return;
            }

            var emptySocket = _session.Lantern.FirstEmptySocket();
            if (emptySocket == Lantern.NoSocket)
            {
                Refuse("The lantern is full. Drag a relic onto a socket to replace it");
                return;
            }

            OnRelicDroppedOnSocket(relic, emptySocket);
        }

        private void OnRelicDroppedOnSocket(RelicDefinition relic, int socket)
        {
            if (IsNightEnding || _session.Lantern.SocketOf(relic) == socket)
            {
                return;
            }

            _session.PlaceRelic(relic, socket);
            _sound.Play(_sound.Bank.PlaceRelic);
        }

        private void RemoveFromLantern(RelicDefinition relic)
        {
            var socket = _session.Lantern.SocketOf(relic);
            if (IsNightEnding || socket == Lantern.NoSocket)
            {
                return;
            }

            _session.Lantern.Clear(socket);
            _sound.Play(_sound.Bank.RemoveRelic);
        }

        private void OnBeamClicked()
        {
            if (IsNightEnding || !_session.CanLightBeam)
            {
                return;
            }

            _session.Changed -= Refresh;
            _report = _session.LightBeam();
            _screen.BeamButton.Lock();
            _screen.BeamSweep.Play(OnBeamSweepFinished);
            _sound.Play(_sound.Bank.BeamSweep);
        }

        private void OnBeamSweepFinished()
        {
            _screen.NightReport.Show(_report);
            if (_report.ShipGuided)
            {
                _sound.Play(_sound.Bank.ShipGuided);
            }

            if (_report.RevealedWaters.Count > 0)
            {
                _sound.Play(_sound.Bank.WatersRevealed);
            }
        }

        private void OnNightReportClosed()
        {
            var report = _report;
            _report = null;
            _session.Changed += Refresh;
            Refresh();
            if (report.DawnBroke)
            {
                ShowDawn(report.Night);
            }
        }

        private void ShowDawn(int nights)
        {
            var rankTitle = _catalog.Balance.RankTitleFor(nights);
            _screen.Dawn.Show(rankTitle, nights, _session.Satchel.Count, _catalog.Relics.Count);
            _sound.Play(_sound.Bank.Dawn);
        }

        private void Refuse(string reason)
        {
            _screen.Toasts.Show(reason, ToastTone.Bad);
            _sound.Play(_sound.Bank.Refusal);
        }
    }
}
