using AzureLight.Content;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class RelicDetailsView : MonoBehaviour
    {
        [SerializeField] private RelicInfoView _info;
        [SerializeField] private GameObject _placeholder;

        public void Show(RelicDefinition relic)
        {
            _placeholder.SetActive(false);
            _info.gameObject.SetActive(true);
            _info.Show(relic);
        }
    }
}
