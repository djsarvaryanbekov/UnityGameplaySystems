using Project.Core;
using Project.Systems.Crafting.UI;
using Project.Systems.Interaction;
using UnityEngine;

namespace Project.Systems.Crafting.Interactables
{
    /// <summary>
    /// A crafting station holds a list of recipes it can produce. Interacting opens the crafting view
    /// scoped to its recipes. Different stations (forge, alchemy table) just have different recipe lists.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CraftingStationInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _displayName = "Crafting Table";
        [SerializeField] private RecipeData[] _recipes;

        public string Prompt => $"Press E to use {_displayName}";
        public bool CanInteract(InteractionContext ctx) => _recipes != null && _recipes.Length > 0;

        public void Interact(InteractionContext ctx)
        {
            if (!ServiceLocator.TryGet<CraftingView>(out var view))
            {
                Debug.LogWarning("CraftingStationInteractable: CraftingView not registered.");
                return;
            }
            view.Open(_recipes);
        }
    }
}
