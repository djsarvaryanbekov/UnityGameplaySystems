using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Systems.Ability.UI
{
    public sealed class AbilitySlotView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image _cooldownOverlay; // type Filled, fills based on remaining
        [SerializeField] private TMP_Text _keyLabel;
        [SerializeField] private TMP_Text _cooldownLabel;

        public void Bind(AbilityData ability, int key)
        {
            if (_keyLabel != null) _keyLabel.text = key.ToString();
            if (_icon != null)
            {
                _icon.sprite = ability?.Icon;
                _icon.enabled = ability?.Icon != null;
            }
            SetCooldown(0f, ability?.Cooldown ?? 0f);
        }

        public void SetCooldown(float remaining, float total)
        {
            if (_cooldownOverlay != null)
                _cooldownOverlay.fillAmount = total > 0f ? remaining / total : 0f;
            if (_cooldownLabel != null)
                _cooldownLabel.text = remaining > 0.05f ? remaining.ToString("0.0") : string.Empty;
        }
    }
}
