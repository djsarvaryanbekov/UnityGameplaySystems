using System;

namespace Project.Systems.Quest
{
    [Serializable]
    public sealed class QuestSaveData
    {
        [Serializable]
        public struct QuestDto
        {
            public string QuestId;
            public QuestState State;
            public int[] Progress;
        }
        public QuestDto[] Quests;
    }
}
