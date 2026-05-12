using Project.Core.Common;
using UnityEngine;

namespace Project.Systems.Inventory
{
    /// <summary>
    /// Base ScriptableObject for any item that can exist in the inventory.
    /// Subclasses (EquipmentItemData) add behavior.
    /// Identity is a SerializableGuid — survives asset rename. Save files reference items by this GUID.
    /// </summary>
    [CreateAssetMenu(menuName = "Project/Items/Item", fileName = "NewItem")]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private SerializableGuid _id;
        [SerializeField] private string _displayName = "New Item";
        [TextArea, SerializeField] private string _description;
        [SerializeField] private Sprite _icon;
        [SerializeField] private ItemCategory _category = ItemCategory.Material;
        [SerializeField, Min(1)] private int _maxStack = 1;

        public SerializableGuid Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public ItemCategory Category => _category;
        public int MaxStack => _maxStack;
        public bool IsStackable => _maxStack > 1;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_id.Equals(default))
            {
                _id = SerializableGuid.NewGuid();
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif
    }
}
