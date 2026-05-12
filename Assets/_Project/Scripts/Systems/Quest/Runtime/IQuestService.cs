using System;
using System.Collections.Generic;

namespace Project.Systems.Quest
{
    public interface IQuestService
    {
        event Action<QuestRuntime> OnQuestStarted;
        event Action<QuestRuntime> OnQuestCompleted;
        event Action<QuestRuntime> OnQuestRewarded;

        IReadOnlyList<QuestRuntime> ActiveQuests { get; }

        bool TryStart(QuestData quest);
        QuestRuntime GetRuntime(QuestData quest);
    }
}
