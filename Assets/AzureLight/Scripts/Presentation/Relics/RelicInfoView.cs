using System.Text;
using AzureLight.Content;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class RelicInfoView : MonoBehaviour
    {
        private const string PlainRelicText = "A steady light with no special effect";

        private readonly StringBuilder _builder = new();

        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private Image _affinityIcon;
        [SerializeField] private TMP_Text _affinity;
        [SerializeField] private TMP_Text _glow;
        [SerializeField] private TMP_Text _effects;
        [SerializeField] private TMP_Text _description;

        public Transform Icon => _icon.transform;

        public void Show(RelicDefinition relic)
        {
            _icon.sprite = relic.Icon;
            _name.text = relic.DisplayName;
            _affinityIcon.sprite = relic.Affinity.Icon;
            _affinity.text = relic.Affinity.DisplayName;
            _affinity.color = relic.Affinity.Color;
            _glow.SetText("{0} glow", relic.Glow);
            _effects.text = DescribeEffects(relic);
            _description.text = relic.Description;
        }

        private string DescribeEffects(RelicDefinition relic)
        {
            if (relic.Effects.Count == 0)
            {
                return PlainRelicText;
            }

            _builder.Clear().Append(relic.Effects[0].Description);
            for (var i = 1; i < relic.Effects.Count; i++)
            {
                _builder.Append('\n').Append(relic.Effects[i].Description);
            }

            return _builder.ToString();
        }
    }
}
