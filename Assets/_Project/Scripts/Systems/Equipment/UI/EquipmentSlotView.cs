using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Systems.Equipment.UI
{
    public sealed class EquipmentSlotView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private EquipmentSlotType _slot;

        public EquipmentSlotType Slot => _slot;
        public event Action<EquipmentSlotType> OnClicked;

        public void Set(EquipmentItemData item)
        {
            if (item == null)
            {
                if (_icon != null) _icon.enabled = false;
                if (_label != null) _label.text = _slot.ToString();
                return;
            }
            if (_icon != null)
            {
                _icon.enabled = true;
                _icon.sprite = item.Icon;
                _icon.preserveAspect = true;
            }
            if (_label != null) _label.text = item.DisplayName;
        }

        public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke(_slot);
    }
}
