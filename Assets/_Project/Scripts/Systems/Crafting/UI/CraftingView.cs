using System;
using System.Collections.Generic;
using Project.Core;
using Project.Core.Events;
using Project.Core.Input;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Crafting.UI
{
    /// <summary>
    /// Crafting panel. Opened by a station with that station's recipes. Closed with C.
    /// Registers itself in the ServiceLocator so stations can look it up directly.
    /// </summary>
    public sealed class CraftingView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Transform _rowsParent;
        [SerializeField] private CraftingRecipeView _rowPrefab;

        private ICraftingService _crafting;
        private IInventory _inventory;
        private IInputProvider _input;
        private IEventBus _bus;

        private readonly List<CraftingRecipeView> _rows = new();
        private RecipeData[] _currentRecipes;

        private Action<ItemAddedEvent> _onItemAdded;
        private Action<ItemRemovedEvent> _onItemRemoved;
        private Action _onCraftingToggled;

        private void Start()
        {
            _crafting = ServiceLocator.Get<ICraftingService>();
            _inventory = ServiceLocator.Get<IInventory>();
            _input = ServiceLocator.Get<IInputProvider>();
            _bus = ServiceLocator.Get<IEventBus>();

            _onItemAdded = _ => RefreshIfOpen();
            _onItemRemoved = _ => RefreshIfOpen();
            _onCraftingToggled = OnToggle;

            _bus.Subscribe(_onItemAdded);
            _bus.Subscribe(_onItemRemoved);
            _input.CraftingToggled += _onCraftingToggled;

            ServiceLocator.Register(this);

            if (_root != null) _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_bus != null)
            {
                _bus.Unsubscribe(_onItemAdded);
                _bus.Unsubscribe(_onItemRemoved);
            }
            if (_input != null) _input.CraftingToggled -= _onCraftingToggled;
        }

        public void Open(RecipeData[] recipes)
        {
            _currentRecipes = recipes;
            Rebuild();
            if (_root != null) _root.SetActive(true);
        }

        public void Close() { if (_root != null) _root.SetActive(false); }

        private void OnToggle() { if (_root != null && _root.activeSelf) Close(); }

        private void RefreshIfOpen() { if (_root != null && _root.activeSelf) Refresh(); }

        private void Rebuild()
        {
            ClearRows();
            if (_currentRecipes == null) return;

            foreach (var recipe in _currentRecipes)
            {
                if (recipe == null) continue;
                var row = Instantiate(_rowPrefab, _rowsParent);
                row.OnCraftClicked += OnCraftClicked;
                row.Set(recipe, _inventory, _crafting.CanCraft(recipe, _inventory));
                _rows.Add(row);
            }
        }

        private void Refresh()
        {
            for (int i = 0; i < _rows.Count && i < _currentRecipes.Length; i++)
            {
                var recipe = _currentRecipes[i];
                if (recipe == null) continue;
                _rows[i].Set(recipe, _inventory, _crafting.CanCraft(recipe, _inventory));
            }
        }

        private void ClearRows()
        {
            foreach (var r in _rows) if (r != null) Destroy(r.gameObject);
            _rows.Clear();
        }

        private void OnCraftClicked(RecipeData recipe)
        {
            var result = _crafting.TryCraft(recipe, _inventory);
            if (result != CraftResult.Success) Debug.Log($"Craft failed: {result}");
        }
    }
}
