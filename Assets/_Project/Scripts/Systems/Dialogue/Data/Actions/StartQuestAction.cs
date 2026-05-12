using Project.Systems.Quest;
using UnityEngine;

namespace Project.Systems.Dialogue
{
    [CreateAssetMenu(menuName = "Project/Dialogue/Actions/Start Quest", fileName = "StartQuestAction")]
    public sealed class StartQuestAction : DialogueActionData
    {
        [SerializeField] private QuestData _quest;

        public override void Execute(DialogueActionContext ctx)
        {
            if (_quest != null && ctx.Quests != null) ctx.Quests.TryStart(_quest);
        }
    }
}
