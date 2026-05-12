using Project.Core;
using Project.Core.Input;
using UnityEngine;

namespace Project.Systems.Save
{
    /// <summary>
    /// Bridges IInputProvider F5/F9 events to the SaveService. Lives on the Bootstrapper.
    /// </summary>
    public sealed class SaveInputHandler : MonoBehaviour
    {
        [SerializeField] private string _quickSlot = "quick";

        private IInputProvider _input;
        private SaveService _save;
        private System.Action _onQuickSave;
        private System.Action _onQuickLoad;

        private void Start()
        {
            _input = ServiceLocator.Get<IInputProvider>();
            _save = ServiceLocator.Get<SaveService>();

            _onQuickSave = () => _save.Save(_quickSlot);
            _onQuickLoad = () => { if (!_save.Load(_quickSlot)) Debug.Log("No save in quick slot."); };

            _input.QuickSavePressed += _onQuickSave;
            _input.QuickLoadPressed += _onQuickLoad;
        }

        private void OnDestroy()
        {
            if (_input == null) return;
            _input.QuickSavePressed -= _onQuickSave;
            _input.QuickLoadPressed -= _onQuickLoad;
        }
    }
}
