using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class IntroView : MonoBehaviour
    {
        [SerializeField] private Modal _modal;
        [SerializeField] private TMP_Text _goal;
        [SerializeField] private Button _startButton;

        public void Initialize(int dawnRadiance)
        {
            _goal.SetText("Reach {0} radiance to bring back the dawn.", dawnRadiance);
            _startButton.onClick.AddListener(_modal.Hide);
        }

        public void Show() => _modal.Show();
    }
}
