using Project.Systems.Inventory;
using Project.Systems.Quest;

namespace Project.Systems.Dialogue
{
    /// <summary>
    /// Provides actions with access to services they need. Built once per dialogue start.
    /// Actions never touch ServiceLocator directly — keeps them testable and explicit.
    /// </summary>
    public readonly struct DialogueActionContext
    {
        public readonly IDialogueService Dialogue;
        public readonly IQuestService Quests;
        public readonly IInventory Inventory;
        public readonly string NpcId;

        public DialogueActionContext(IDialogueService dialogue, IQuestService quests,
                                     IInventory inventory, string npcId)
        {
            Dialogue = dialogue;
            Quests = quests;
            Inventory = inventory;
            NpcId = npcId;
        }
    }
}
