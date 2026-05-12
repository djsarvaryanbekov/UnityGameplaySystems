using Project.Core.Common;
using UnityEngine;

namespace Project.Systems.Dialogue
{
    [CreateAssetMenu(menuName = "Project/Dialogue/Dialogue", fileName = "NewDialogue")]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] private SerializableGuid _id;
        [SerializeField] private DialogueNode[] _nodes;

        public SerializableGuid Id => _id;
        public DialogueNode[] Nodes => _nodes;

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
