using NUnit.Framework;
using Project.Core.Events;
using Project.Systems.Crafting;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Tests.EditMode
{
    public class CraftingServiceTests
    {
        private ItemData _ore, _wood, _sword;
        private RecipeData _swordRecipe;
        private InventoryService _inv;
        private CraftingService _crafting;
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _ore = ScriptableObject.CreateInstance<ItemData>();
            SetMaxStack(_ore, 50);
            _wood = ScriptableObject.CreateInstance<ItemData>();
            SetMaxStack(_wood, 50);
            _sword = ScriptableObject.CreateInstance<ItemData>();
            SetMaxStack(_sword, 1);

            _swordRecipe = ScriptableObject.CreateInstance<RecipeData>();
            SetRecipe(_swordRecipe,
                ingredients: new[]
                {
                    new IngredientRequirement { Item = _ore, Amount = 3 },
                    new IngredientRequirement { Item = _wood, Amount = 1 }
                },
                result: _sword,
                resultAmount: 1);

            _bus = new EventBus();
            _inv = new InventoryService(10, _bus, null);
            _crafting = new CraftingService(_bus);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in new Object[] { _ore, _wood, _sword, _swordRecipe })
                Object.DestroyImmediate(o);
        }

        [Test]
        public void CanCraft_WithAllIngredients_ReturnsTrue()
        {
            _inv.TryAdd(_ore, 3);
            _inv.TryAdd(_wood, 1);
            Assert.IsTrue(_crafting.CanCraft(_swordRecipe, _inv));
        }

        [Test]
        public void CanCraft_MissingIngredient_ReturnsFalse()
        {
            _inv.TryAdd(_ore, 3); // no wood
            Assert.IsFalse(_crafting.CanCraft(_swordRecipe, _inv));
        }

        [Test]
        public void TryCraft_Success_ConsumesIngredients_AddsResult()
        {
            _inv.TryAdd(_ore, 3);
            _inv.TryAdd(_wood, 1);

            var result = _crafting.TryCraft(_swordRecipe, _inv);

            Assert.AreEqual(CraftResult.Success, result);
            Assert.AreEqual(0, _inv.CountOf(_ore));
            Assert.AreEqual(0, _inv.CountOf(_wood));
            Assert.AreEqual(1, _inv.CountOf(_sword));
        }

        [Test]
        public void TryCraft_MissingIngredients_DoesNotMutateInventory()
        {
            _inv.TryAdd(_ore, 2);
            _inv.TryAdd(_wood, 1);

            var result = _crafting.TryCraft(_swordRecipe, _inv);

            Assert.AreEqual(CraftResult.MissingIngredients, result);
            Assert.AreEqual(2, _inv.CountOf(_ore));
            Assert.AreEqual(1, _inv.CountOf(_wood));
            Assert.AreEqual(0, _inv.CountOf(_sword));
        }

        [Test]
        public void TryCraft_PublishesItemCraftedEvent()
        {
            _inv.TryAdd(_ore, 3);
            _inv.TryAdd(_wood, 1);
            RecipeData received = null;
            _bus.Subscribe<ItemCraftedEvent>(e => received = e.Recipe);

            _crafting.TryCraft(_swordRecipe, _inv);

            Assert.AreSame(_swordRecipe, received);
        }

        private static void SetMaxStack(ItemData item, int max)
        {
            typeof(ItemData)
                .GetField("_maxStack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(item, max);
        }

        private static void SetRecipe(RecipeData r, IngredientRequirement[] ingredients, ItemData result, int resultAmount)
        {
            var t = typeof(RecipeData);
            var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            t.GetField("_ingredients", bf).SetValue(r, ingredients);
            t.GetField("_result", bf).SetValue(r, result);
            t.GetField("_resultAmount", bf).SetValue(r, resultAmount);
        }
    }
}
