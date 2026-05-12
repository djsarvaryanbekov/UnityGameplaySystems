using Project.Systems.Ability;
using Project.Systems.Crafting;
using Project.Systems.Dialogue;
using Project.Systems.Equipment;
using Project.Systems.Inventory;
using Project.Systems.Quest;

namespace Project.Core.Events
{
    // Inter-system event payloads. All are readonly structs to avoid GC pressure.
    // Events are how systems talk without holding references to each other.

    public readonly struct ItemAddedEvent
    {
        public readonly ItemData Item;
        public readonly int Amount;
        public ItemAddedEvent(ItemData item, int amount) { Item = item; Amount = amount; }
    }

    public readonly struct ItemRemovedEvent
    {
        public readonly ItemData Item;
        public readonly int Amount;
        public ItemRemovedEvent(ItemData item, int amount) { Item = item; Amount = amount; }
    }

    public readonly struct EquipmentChangedEvent
    {
        public readonly EquipmentSlotType Slot;
        public readonly EquipmentItemData NewItem; // null when unequipped
        public EquipmentChangedEvent(EquipmentSlotType slot, EquipmentItemData newItem)
        { Slot = slot; NewItem = newItem; }
    }

    public readonly struct QuestStartedEvent
    {
        public readonly QuestData Quest;
        public QuestStartedEvent(QuestData q) { Quest = q; }
    }

    public readonly struct QuestCompletedEvent
    {
        public readonly QuestData Quest;
        public QuestCompletedEvent(QuestData q) { Quest = q; }
    }

    public readonly struct NpcTalkedEvent
    {
        public readonly string NpcId;
        public NpcTalkedEvent(string npcId) { NpcId = npcId; }
    }

    public readonly struct DialogueStartedEvent
    {
        public readonly DialogueData Dialogue;
        public DialogueStartedEvent(DialogueData d) { Dialogue = d; }
    }

    public readonly struct DialogueEndedEvent
    {
        public readonly DialogueData Dialogue;
        public DialogueEndedEvent(DialogueData d) { Dialogue = d; }
    }

    public readonly struct ItemCraftedEvent
    {
        public readonly RecipeData Recipe;
        public ItemCraftedEvent(RecipeData recipe) { Recipe = recipe; }
    }

    public readonly struct AbilityUsedEvent
    {
        public readonly AbilityData Ability;
        public AbilityUsedEvent(AbilityData a) { Ability = a; }
    }

    public readonly struct LevelGeneratedEvent
    {
        public readonly int Seed;
        public LevelGeneratedEvent(int seed) { Seed = seed; }
    }

    public readonly struct SaveLoadedEvent
    {
        public readonly string Slot;
        public SaveLoadedEvent(string slot) { Slot = slot; }
    }
}
