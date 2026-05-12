using System;
using UnityEngine;

namespace Project.Systems.Dialogue
{
    [Serializable]
    public struct DialogueChoice
    {
        [TextArea] public string Text;
        public DialogueActionData[] Actions;
        public int NextNodeIndex; // -1 to end
    }
}
