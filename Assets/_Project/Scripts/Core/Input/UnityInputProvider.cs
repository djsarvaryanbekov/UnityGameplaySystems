using System;
using UnityEngine;

namespace Project.Core.Input
{
    /// <summary>
    /// Concrete IInputProvider using legacy UnityEngine.Input. MonoBehaviour because it polls keys.
    /// Swap by writing a second IInputProvider against the new Input System and re-registering.
    /// </summary>
    public sealed class UnityInputProvider : MonoBehaviour, IInputProvider
    {
        public event Action InteractPressed;
        public event Action InventoryToggled;
        public event Action QuestLogToggled;
        public event Action CraftingToggled;
        public event Action<int> HotbarPressed;
        public event Action QuickSavePressed;
        public event Action QuickLoadPressed;
        public event Action RegenerateDungeonPressed;

        public Vector2 MoveAxis { get; private set; }
        public Vector2 LookAxis { get; private set; }

        private void Update()
        {
            MoveAxis = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"),
                                   UnityEngine.Input.GetAxisRaw("Vertical"));
            LookAxis = new Vector2(UnityEngine.Input.GetAxis("Mouse X"),
                                   UnityEngine.Input.GetAxis("Mouse Y"));

            if (UnityEngine.Input.GetKeyDown(KeyCode.E))  InteractPressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.I))  InventoryToggled?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.Q))  QuestLogToggled?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.C))  CraftingToggled?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.F5)) QuickSavePressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.F9)) QuickLoadPressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.R))  RegenerateDungeonPressed?.Invoke();

            for (int i = 0; i < 5; i++)
                if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1 + i)) HotbarPressed?.Invoke(i + 1);
        }
    }
}
