using System;
using System.Collections.Generic;
using AzureLight.Content;
using AzureLight.Core;
using TMPro;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class LanternView : MonoBehaviour
    {
        public event Action<RelicDefinition> RelicHovered;

        public event Action<RelicDefinition> RelicClicked;

        private const float FaintestHalo = 0.2f;
        private const float BrightestHalo = 0.85f;

        private readonly List<SocketView> _sockets = new();
        private readonly List<SocketLinkView> _links = new();

        [SerializeField] private RectTransform _socketRoot;
        [SerializeField] private RectTransform _linkRoot;
        [SerializeField] private SocketView _socketPrefab;
        [SerializeField] private SocketLinkView _linkPrefab;
        [SerializeField] private float _ringRadius = 200f;
        [SerializeField] private Fader _halo;
        [SerializeField] private CountingText _radiance;
        [SerializeField] private Pulse _radiancePulse;
        [SerializeField] private TMP_Text _formula;

        public void Initialize(int socketCount, RelicDrag drag)
        {
            var ring = new SocketRing(socketCount, _ringRadius);
            for (var i = 0; i < socketCount; i++)
            {
                var link = Instantiate(_linkPrefab, _linkRoot);
                link.Connect(ring.PositionOf(i), ring.PositionOf(i + 1));
                _links.Add(link);

                var socket = Instantiate(_socketPrefab, _socketRoot);
                ((RectTransform)socket.transform).anchoredPosition = ring.PositionOf(i);
                socket.Initialize(i, drag);
                socket.Hovered += OnSocketHovered;
                socket.Clicked += OnSocketClicked;
                _sockets.Add(socket);
            }

            _radiance.Show(0);
        }

        public void Refresh(GameSession session)
        {
            var beam = session.Beam;
            for (var i = 0; i < _sockets.Count; i++)
            {
                _sockets[i].Refresh(session.Lantern.RelicAt(i)?.AsDefinition(), beam.GlowAt(i), beam.BonusGlowAt(i));
                _links[i].SetResonant(IsResonant(session, i));
            }

            if (beam.Radiance != _radiance.Target)
            {
                _radiance.CountTo(beam.Radiance);
                _radiancePulse.Play();
            }

            if (beam.BoostPercent > 0)
            {
                _formula.SetText("{0} glow, +{1}% beam", beam.TotalGlow, beam.BoostPercent);
            }
            else
            {
                _formula.SetText("{0} glow", beam.TotalGlow);
            }

            var brightness = Mathf.Clamp01((float)beam.Radiance / session.DawnRadiance);
            _halo.FadeTo(beam.Radiance == 0 ? 0f : Mathf.Lerp(FaintestHalo, BrightestHalo, brightness));
        }

        private static bool IsResonant(GameSession session, int socket)
        {
            var next = session.Lantern.NextSocket(socket);
            if (session.Lantern.RelicAt(socket) == null || session.Lantern.RelicAt(next) == null)
            {
                return false;
            }

            return session.Beam.BonusGlowAt(socket) > 0 || session.Beam.BonusGlowAt(next) > 0;
        }

        private void OnSocketHovered(RelicDefinition relic) => RelicHovered?.Invoke(relic);

        private void OnSocketClicked(RelicDefinition relic) => RelicClicked?.Invoke(relic);
    }
}
