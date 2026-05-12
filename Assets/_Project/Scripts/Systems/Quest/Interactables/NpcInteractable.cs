using Project.Core;
using Project.Core.Events;
using Project.Systems.Interaction;
using UnityEngine;

namespace Project.Systems.Quest.Interactables
{
    /// <summary>
    /// Base NPC. Pressing E publishes NpcTalkedEvent so quest objectives can react
    /// without knowing dialogue exists.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class NpcInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _npcId = "Npc";
        [SerializeField] private string _displayName = "Villager";

        public string NpcId => _npcId;
        public string Prompt => $"Press E to talk to {_displayName}";
        public bool CanInteract(InteractionContext ctx) => true;

        public virtual void Interact(InteractionContext ctx)
        {
            var bus = ServiceLocator.Get<IEventBus>();
            bus.Publish(new NpcTalkedEvent(_npcId));
        }
    }
}
