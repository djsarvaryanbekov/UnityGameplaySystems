using UnityEngine;

namespace Project.Systems.Interaction
{
    /// <summary>
    /// Passed to IInteractable.Interact. Lets the implementer know who interacted and from where.
    /// </summary>
    public readonly struct InteractionContext
    {
        public readonly GameObject Source;
        public readonly Vector3 SourcePosition;

        public InteractionContext(GameObject source)
        {
            Source = source;
            SourcePosition = source != null ? source.transform.position : Vector3.zero;
        }
    }
}
