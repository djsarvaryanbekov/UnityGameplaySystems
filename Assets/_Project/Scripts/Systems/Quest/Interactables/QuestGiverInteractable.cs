using Project.Core;
using Project.Systems.Interaction;
using UnityEngine;

namespace Project.Systems.Quest.Interactables
{
    /// <summary>
    /// NPC that hands out a quest on first interaction. Used in scenes that don't have dialogue yet.
    /// </summary>
    public sealed class QuestGiverInteractable : NpcInteractable
    {
        [SerializeField] private QuestData _quest;

        public override void Interact(InteractionContext ctx)
        {
            base.Interact(ctx);
            if (_quest == null) return;
            var quests = ServiceLocator.Get<IQuestService>();
            quests.TryStart(_quest);
        }
    }
}
