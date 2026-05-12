using Project.Core;
using Project.Core.Input;
using UnityEngine;

namespace Project.Systems.Interaction
{
    /// <summary>
    /// Detects the IInteractable in front of the player and dispatches Interact() on E.
    /// Sibling MonoBehaviour to PlayerController — does not modify it.
    /// </summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] private Transform _rayOrigin;
        [SerializeField] private float _range = 3f;
        [SerializeField] private LayerMask _interactableMask = ~0;

        [Header("UI")]
        [SerializeField] private InteractionPromptView _promptView;

        private IInputProvider _input;
        private IInteractable _current;

        private void Start()
        {
            _input = ServiceLocator.Get<IInputProvider>();
            _input.InteractPressed += OnInteractPressed;
            if (_rayOrigin == null) _rayOrigin = Camera.main != null ? Camera.main.transform : transform;
        }

        private void OnDestroy()
        {
            if (_input != null) _input.InteractPressed -= OnInteractPressed;
        }

        private void Update() => UpdateFocus();

        private void UpdateFocus()
        {
            IInteractable found = null;

            if (Physics.Raycast(_rayOrigin.position, _rayOrigin.forward,
                                out var hit, _range, _interactableMask, QueryTriggerInteraction.Collide))
            {
                found = hit.collider.GetComponentInParent<IInteractable>();
            }

            if (found == _current) return;
            _current = found;

            if (_promptView == null) return;
            if (_current != null && _current.CanInteract(BuildContext()))
                _promptView.Show(_current.Prompt);
            else
                _promptView.Hide();
        }

        private void OnInteractPressed()
        {
            if (_current == null) return;
            var ctx = BuildContext();
            if (!_current.CanInteract(ctx)) return;
            _current.Interact(ctx);
            UpdateFocus(); // a pickup may have destroyed itself
        }

        private InteractionContext BuildContext() => new(gameObject);
    }
}
