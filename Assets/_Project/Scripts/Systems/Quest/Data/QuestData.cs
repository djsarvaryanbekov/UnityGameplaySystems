using Project.Core.Common;
using UnityEngine;

namespace Project.Systems.Quest
{
    [CreateAssetMenu(menuName = "Project/Quests/Quest", fileName = "NewQuest")]
    public sealed class QuestData : ScriptableObject
    {
        [SerializeField] private SerializableGuid _id;
        [SerializeField] private string _title = "New Quest";
        [TextArea, SerializeField] private string _description;
        [SerializeField] private ObjectiveData[] _objectives;
        [SerializeField] private QuestReward[] _rewards;

        public SerializableGuid Id => _id;
        public string Title => _title;
        public string Description => _description;
        public ObjectiveData[] Objectives => _objectives;
        public QuestReward[] Rewards => _rewards;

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
