using AzureLight.Content;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class GameScreen : MonoBehaviour
    {
        [field: SerializeField] public SkyView Sky { get; private set; }

        [field: SerializeField] public StatusBarView StatusBar { get; private set; }

        [field: SerializeField] public SoundToggleView SoundToggle { get; private set; }

        [field: SerializeField] public ShoreView Shore { get; private set; }

        [field: SerializeField] public ShipView Ship { get; private set; }

        [field: SerializeField] public LanternView Lantern { get; private set; }

        [field: SerializeField] public BeamButtonView BeamButton { get; private set; }

        [field: SerializeField] public SatchelView Satchel { get; private set; }

        [field: SerializeField] public RelicDetailsView Details { get; private set; }

        [field: SerializeField] public RelicDrag Drag { get; private set; }

        [field: SerializeField] public FlyingIcon FlyingIcon { get; private set; }

        [field: SerializeField] public ToastView Toasts { get; private set; }

        [field: SerializeField] public BeamSweep BeamSweep { get; private set; }

        [field: SerializeField] public NightReportView NightReport { get; private set; }

        [field: SerializeField] public IntroView Intro { get; private set; }

        [field: SerializeField] public DawnView Dawn { get; private set; }

        public void Initialize(GameCatalog catalog, SoundPlayer sound)
        {
            StatusBar.Initialize(catalog);
            SoundToggle.Initialize(sound);
            Shore.Initialize(catalog);
            Lantern.Initialize(catalog.SocketCount, Drag);
            BeamButton.Initialize();
            Satchel.Initialize(catalog.Relics.Count, Drag);
            NightReport.Initialize();
            Intro.Initialize(catalog.DawnRadiance);
            Dawn.Initialize();
        }
    }
}
