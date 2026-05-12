using Project.Core.Events;
using Project.Systems.Crafting;
using UnityEngine;

namespace Project.Systems.Quest
{
    [CreateAssetMenu(menuName = "Project/Quests/Objectives/Craft Item", fileName = "CraftItem")]
    public sealed class CraftItemObjective : ObjectiveData
    {
        [SerializeField] private RecipeData _recipe;
        [SerializeField, Min(1)] private int _amount = 1;

        public RecipeData Recipe => _recipe;
        public int Amount => _amount;

        public override ObjectiveRuntime CreateRuntime(IEventBus bus) =>
            new CraftItemObjectiveRuntime(this, bus);
    }
}
