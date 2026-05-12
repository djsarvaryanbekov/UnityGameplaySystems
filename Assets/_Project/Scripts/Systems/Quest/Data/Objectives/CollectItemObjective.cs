using Project.Core.Events;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Quest
{
    [CreateAssetMenu(menuName = "Project/Quests/Objectives/Collect Item", fileName = "CollectItem")]
    public sealed class CollectItemObjective : ObjectiveData
    {
        [SerializeField] private ItemData _item;
        [SerializeField, Min(1)] private int _amount = 1;

        public ItemData Item => _item;
        public int Amount => _amount;

        public override ObjectiveRuntime CreateRuntime(IEventBus bus) =>
            new CollectItemObjectiveRuntime(this, bus);
    }
}
