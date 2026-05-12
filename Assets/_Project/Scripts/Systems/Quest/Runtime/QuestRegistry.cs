using System.Collections.Generic;
using UnityEngine;

namespace Project.Systems.Quest
{
    /// <summary>
    /// Maps quest GUID string -> QuestData. Same pattern as ItemRegistry.
    /// </summary>
    [CreateAssetMenu(menuName = "Project/Registries/Quest Registry", fileName = "QuestRegistry")]
    public sealed class QuestRegistry : ScriptableObject
    {
        [SerializeField] private QuestData[] _quests;

        private Dictionary<string, QuestData> _byId;

        public QuestData Resolve(string guid)
        {
            if (_byId == null) Build();
            return _byId.TryGetValue(guid, out var q) ? q : null;
        }

        private void Build()
        {
            _byId = new Dictionary<string, QuestData>(_quests?.Length ?? 0);
            if (_quests == null) return;
            foreach (var q in _quests)
                if (q != null) _byId[q.Id.ToString()] = q;
        }

#if UNITY_EDITOR
        [ContextMenu("Auto-Populate From Project")]
        private void AutoPopulate()
        {
            var guids = UnityEditor.AssetDatabase.FindAssets("t:QuestData");
            var list = new List<QuestData>();
            foreach (var g in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(g);
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<QuestData>(path);
                if (asset != null) list.Add(asset);
            }
            _quests = list.ToArray();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
