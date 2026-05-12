using Project.Core.Common;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Crafting
{
    [CreateAssetMenu(menuName = "Project/Crafting/Recipe", fileName = "NewRecipe")]
    public sealed class RecipeData : ScriptableObject
    {
        [SerializeField] private SerializableGuid _id;
        [SerializeField] private string _displayName = "New Recipe";
        [SerializeField] private IngredientRequirement[] _ingredients;
        [SerializeField] private ItemData _result;
        [SerializeField, Min(1)] private int _resultAmount = 1;

        public SerializableGuid Id => _id;
        public string DisplayName => _displayName;
        public IngredientRequirement[] Ingredients => _ingredients;
        public ItemData Result => _result;
        public int ResultAmount => _resultAmount;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_id.Equals(default))
            {
                _id = SerializableGuid.NewGuid();
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif
    }
}
