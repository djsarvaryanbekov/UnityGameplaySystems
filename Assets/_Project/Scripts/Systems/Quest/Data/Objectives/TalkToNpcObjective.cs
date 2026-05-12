using Project.Core.Events;
using UnityEngine;

namespace Project.Systems.Quest
{
    [CreateAssetMenu(menuName = "Project/Quests/Objectives/Talk To NPC", fileName = "TalkToNpc")]
    public sealed class TalkToNpcObjective : ObjectiveData
    {
        [SerializeField] private string _npcId;
        public string NpcId => _npcId;

        public override ObjectiveRuntime CreateRuntime(IEventBus bus) =>
            new TalkToNpcObjectiveRuntime(this, bus);
    }
}
