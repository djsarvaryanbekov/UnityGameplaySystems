using Project.Core;
using Project.Systems.Interaction;
using UnityEngine;

namespace Project.Systems.LevelGen.Interactables
{
    /// <summary>
    /// Entering the portal generates a fresh dungeon with a random seed. The DungeonDebugView
    /// listens on DungeonState.OnSeedChanged and handles the actual render + player teleport.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class DungeonPortalInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _label = "Dungeon Portal";

        public string Prompt => $"Press E to enter {_label}";
        public bool CanInteract(InteractionContext ctx) => true;

        public void Interact(InteractionContext ctx)
        {
            var state = ServiceLocator.Get<DungeonState>();
            state.SetSeed(Random.Range(int.MinValue, int.MaxValue));
        }
    }
}
