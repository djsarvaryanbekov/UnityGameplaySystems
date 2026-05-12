using Project.Core.Events;
using Project.Systems.Ability;
using UnityEngine;

namespace Project.Systems.Quest
{
    [CreateAssetMenu(menuName = "Project/Quests/Objectives/Use Ability", fileName = "UseAbility")]
    public sealed class UseAbilityObjective : ObjectiveData
    {
        [SerializeField] private AbilityData _ability;
        [SerializeField, Min(1)] private int _amount = 1;

        public AbilityData Ability => _ability;
        public int Amount => _amount;

        public override ObjectiveRuntime CreateRuntime(IEventBus bus) =>
            new UseAbilityObjectiveRuntime(this, bus);
    }
}
