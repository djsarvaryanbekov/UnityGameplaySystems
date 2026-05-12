using System;
using UnityEngine;

namespace Project.Core.Input
{
    /// <summary>
    /// Abstraction over input. Lets PlayerController and tests depend on an interface
    /// rather than UnityEngine.Input directly.
    /// </summary>
    public interface IInputProvider
    {
        event Action InteractPressed;          // E
        event Action InventoryToggled;         // I
        event Action QuestLogToggled;          // Q
        event Action CraftingToggled;          // C  (closes the crafting panel)
        event Action<int> HotbarPressed;       // 1..5
        event Action QuickSavePressed;         // F5
        event Action QuickLoadPressed;         // F9
        event Action RegenerateDungeonPressed; // R

        Vector2 MoveAxis { get; }
        Vector2 LookAxis { get; }
    }
}
