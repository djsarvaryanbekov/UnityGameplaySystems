using System.Collections.Generic;
using UnityEngine;

namespace Project.Systems.Inventory
{
    /// <summary>
    /// Maps SerializableGuid string -> ItemData. Populated in the editor (Auto-Populate context menu).
    /// Consumed at load time by InventoryService and EquipmentService to rehydrate item references.
    /// </summary>
    [CreateAssetMenu(menuName = "Project/Registries/Item Registry", fileName = "ItemRegistry")]
    public sealed class ItemRegistry : ScriptableObject
    {
        [SerializeField] private ItemData[] _items;

        private Dictionary<string, ItemData> _byId;

        public ItemData Resolve(string guid)
        {
            if (_byId == null) Build();
            return _byId.TryGetValue(guid, out var item) ? item : null;
        }

        private void Build()
        {
            _byId = new Dictionary<string, ItemData>(_items?.Length ?? 0);
            if (_items == null) return;
            foreach (var item in _items)
                if (item != null) _byId[item.Id.ToString()] = item;
        }

#if UNITY_EDITOR
        [ContextMenu("Auto-Populate From Project")]
        private void AutoPopulate()
        {
            var guids = UnityEditor.AssetDatabase.FindAssets("t:ItemData");
            var list = new List<ItemData>();
            foreach (var g in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(g);
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<ItemData>(path);
                if (asset != null) list.Add(asset);
            }
            _items = list.ToArray();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
