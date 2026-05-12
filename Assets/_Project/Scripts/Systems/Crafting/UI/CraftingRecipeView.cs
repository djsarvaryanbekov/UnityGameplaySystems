using System;
using System.Text;
using Project.Systems.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Systems.Crafting.UI
{
    /// <summary>
    /// One row in the crafting panel. Shows recipe name, ingredients with player's counts,
    /// and a craft button enabled only when the recipe is craftable.
    /// </summary>
    public sealed class CraftingRecipeView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _ingredients;
        [SerializeField] private Button _craftButton;

        private RecipeData _recipe;
        public event Action<RecipeData> OnCraftClicked;

        private void Awake()
        {
            if (_craftButton != null)
                _craftButton.onClick.AddListener(() => OnCraftClicked?.Invoke(_recipe));
        }

        public void Set(RecipeData recipe, IInventory inventory, bool canCraft)
        {
            _recipe = recipe;
            if (_title != null)
                _title.text = $"{recipe.DisplayName}  ->  {recipe.Result.DisplayName} x{recipe.ResultAmount}";
            if (_ingredients != null)
            {
                var sb = new StringBuilder();
                if (recipe.Ingredients != null)
                    foreach (var req in recipe.Ingredients)
                    {
                        int have = inventory.CountOf(req.Item);
                        sb.Append(req.Item.DisplayName).Append(": ")
                          .Append(have).Append('/').AppendLine(req.Amount.ToString());
                    }
                _ingredients.text = sb.ToString();
            }
            if (_craftButton != null) _craftButton.interactable = canCraft;
        }
    }
}
