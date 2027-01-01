using System;
using AzureLight.Content;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameCatalog _catalog;
        [SerializeField] private GameScreen _screenPrefab;
        [SerializeField] private SoundPlayer _sound;

        private GameScreen _screen;
        private GameSession _session;
        private GamePresenter _presenter;

        private void Start() => StartGame();

        private void OnDestroy() => ReleaseGame();

        private void StartGame()
        {
            _session = new GameSession(_catalog, new SeededRandomSource(Environment.TickCount));
            _screen = Instantiate(_screenPrefab);
            _screen.Initialize(_catalog, _sound);
            _screen.StatusBar.RestartRequested += RestartGame;
            _screen.Dawn.RestartRequested += RestartGame;
            _presenter = new GamePresenter(_catalog, _session, _screen, _sound);
            _screen.Intro.Show();
        }

        private void RestartGame()
        {
            ReleaseGame();
            Destroy(_screen.gameObject);
            StartGame();
        }

        private void ReleaseGame()
        {
            if (_session == null)
            {
                return;
            }

            _screen.StatusBar.RestartRequested -= RestartGame;
            _screen.Dawn.RestartRequested -= RestartGame;
            _presenter.Dispose();
            _session.Dispose();
            _session = null;
        }
    }
}
