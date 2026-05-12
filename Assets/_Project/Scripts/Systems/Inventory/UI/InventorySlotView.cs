using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Systems.Inventory.UI
{
    public sealed class InventorySlotView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private GameObject _emptyOverlay;

        public event Action<int> OnClicked;
        public int Index { get; private set; }

        public void Initialize(int index) => Index = index;

        public void Set(InventorySlot slot)
        {
            if (slot.IsEmpty)
            {
                if (_icon != null) _icon.enabled = false;
                if (_count != null) _count.text = string.Empty;
                if (_emptyOverlay != null) _emptyOverlay.SetActive(true);
                return;
            }
            if (_icon != null)
            {
                _icon.enabled = true;
                _icon.sprite = slot.Item.Icon;
                _icon.preserveAspect = true;
            }
            if (_count != null)
                _count.text = slot.Item.IsStackable && slot.Amount > 1 ? slot.Amount.ToString() : string.Empty;
            if (_emptyOverlay != null) _emptyOverlay.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke(Index);
    }
}
