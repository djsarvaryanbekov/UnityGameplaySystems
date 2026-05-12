using System;
using UnityEngine;

namespace Project.Systems.Dialogue
{
    [Serializable]
    public struct DialogueNode
    {
        public string Speaker;
        [TextArea(2, 6)] public string Text;
        public DialogueChoice[] Choices;
    }
}
