using System.Collections.Generic;
using UnityEngine;

namespace Project.Systems.Ability
{
    [CreateAssetMenu(menuName = "Project/Registries/Ability Registry", fileName = "AbilityRegistry")]
    public sealed class AbilityRegistry : ScriptableObject
    {
        [SerializeField] private AbilityData[] _abilities;
        private Dictionary<string, AbilityData> _byId;

        public AbilityData Resolve(string guid)
        {
            if (_byId == null) Build();
            return _byId.TryGetValue(guid, out var a) ? a : null;
        }

        private void Build()
        {
            _byId = new Dictionary<string, AbilityData>(_abilities?.Length ?? 0);
            if (_abilities == null) return;
            foreach (var a in _abilities)
                if (a != null) _byId[a.Id.ToString()] = a;
        }

#if UNITY_EDITOR
        [ContextMenu("Auto-Populate From Project")]
        private void AutoPopulate()
        {
            var guids = UnityEditor.AssetDatabase.FindAssets("t:AbilityData");
            var list = new List<AbilityData>();
            foreach (var g in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(g);
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<AbilityData>(path);
                if (asset != null) list.Add(asset);
            }
            _abilities = list.ToArray();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
