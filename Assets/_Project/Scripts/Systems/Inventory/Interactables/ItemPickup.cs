using Project.Core;
using Project.Systems.Interaction;
using UnityEngine;

namespace Project.Systems.Inventory.Interactables
{
    /// <summary>
    /// World-space item. Interact to add to inventory.
    /// Destroys itself only if the full amount was added (overflow stays in the world).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData _item;
        [SerializeField, Min(1)] private int _amount = 1;

        public string Prompt =>
            _item == null ? "(no item assigned)" :
            _amount > 1   ? $"Press E to pick up {_item.DisplayName} x{_amount}" :
                            $"Press E to pick up {_item.DisplayName}";

        public bool CanInteract(InteractionContext ctx) => _item != null;

        public void Interact(InteractionContext ctx)
        {
            if (_item == null) return;
            if (!ServiceLocator.TryGet<IInventory>(out var inv))
            {
                Debug.LogWarning("ItemPickup: no IInventory registered.");
                return;
            }

            int added = inv.TryAdd(_item, _amount);
            if (added == _amount) Destroy(gameObject);
            else if (added > 0) _amount -= added;
            // added == 0: inventory full. Pickup remains.
        }
    }
}
