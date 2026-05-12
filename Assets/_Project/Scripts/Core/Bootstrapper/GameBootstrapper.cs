using Project.Core.Events;
using Project.Core.Input;
using Project.Core.Stats;
using Project.Systems.Ability;
using Project.Systems.Crafting;
using Project.Systems.Dialogue;
using Project.Systems.Equipment;
using Project.Systems.Inventory;
using Project.Systems.LevelGen;
using Project.Systems.Quest;
using Project.Systems.Save;
using UnityEngine;

namespace Project.Core
{
    /// <summary>
    /// Composition root. Wires services together, registers them in the ServiceLocator,
    /// and registers ISaveables with the SaveService in a fixed order.
    ///
    /// Execution order is forced negative so all other MonoBehaviours can resolve services in Start().
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [Header("Registries")]
        [SerializeField] private ItemRegistry _itemRegistry;
        [SerializeField] private QuestRegistry _questRegistry;
        [SerializeField] private AbilityRegistry _abilityRegistry;

        [Header("Scene References")]
        [SerializeField] private Project.Core.Player.PlayerController _player;
        [SerializeField] private PlayerStats _playerStats;
        [SerializeField] private UnityInputProvider _inputProvider;
        [SerializeField] private Camera _playerCamera;

        [Header("Inventory")]
        [SerializeField, Min(1)] private int _inventoryCapacity = 20;

        private void Awake()
        {
            ServiceLocator.Clear();

            // --- Core ---
            IEventBus bus = new EventBus();
            ServiceLocator.Register(bus);
            ServiceLocator.Register<IInputProvider>(_inputProvider);
            ServiceLocator.Register<IPlayerStats>(_playerStats);

            // --- Inventory + Equipment ---
            var inventory = new InventoryService(_inventoryCapacity, bus, _itemRegistry);
            ServiceLocator.Register<IInventory>(inventory);

            var equipment = new EquipmentService(inventory, _playerStats, bus, _itemRegistry);
            ServiceLocator.Register<IEquipmentService>(equipment);

            // --- Quest (depends on bus + IInventory) ---
            var quests = new QuestService(bus, inventory, _questRegistry);
            ServiceLocator.Register<IQuestService>(quests);

            // --- Dialogue (depends on bus + IQuestService + IInventory) ---
            var dialogue = new DialogueService(bus, quests, inventory);
            ServiceLocator.Register<IDialogueService>(dialogue);

            // --- Crafting ---
            var crafting = new CraftingService(bus);
            ServiceLocator.Register<ICraftingService>(crafting);

            // --- Ability ---
            var abilities = new AbilityService(_playerStats, inventory, bus, _abilityRegistry);
            if (_playerCamera != null) abilities.SetCameraTransform(_playerCamera.transform);
            ServiceLocator.Register<IAbilityService>(abilities);

            // --- LevelGen state ---
            var dungeonState = new DungeonState(bus);
            ServiceLocator.Register(dungeonState);

            // --- Save service + registry ---
            var saveRegistry = new SaveRegistry();
            var saveProvider = new JsonFileSaveProvider();
            var saveSerializer = new JsonSaveSerializer();
            var saveService = new SaveService(saveRegistry, saveProvider, saveSerializer, bus);
            ServiceLocator.Register<ISaveRegistry>(saveRegistry);
            ServiceLocator.Register(saveService);

            // Register ISaveables in deterministic order. Order matters when one system's restore
            // produces events the next would consume — inventory before equipment, etc.
            saveRegistry.Register(inventory);
            saveRegistry.Register(equipment);
            saveRegistry.Register(quests);
            if (_player != null) saveRegistry.Register(_player);
            saveRegistry.Register(dialogue);
            saveRegistry.Register(abilities);
            saveRegistry.Register(dungeonState);

            // Player wiring.
            if (_player != null) _player.Initialize(_inputProvider);

            // Attach the F5/F9 save handler.
            gameObject.AddComponent<SaveInputHandler>();
        }

        private void OnDestroy() => ServiceLocator.Clear();
    }
}
