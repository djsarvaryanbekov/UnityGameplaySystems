using Project.Core.Events;
using UnityEngine;

namespace Project.Systems.Quest
{
    /// <summary>
    /// Abstract objective definition. One subclass per kind of objective.
    /// Each overrides CreateRuntime() to produce its own tracker that subscribes to the right bus event.
    /// </summary>
    public abstract class ObjectiveData : ScriptableObject
    {
        [SerializeField] private string _description = "Objective description";
        public string Description => _description;

        public abstract ObjectiveRuntime CreateRuntime(IEventBus bus);
    }
}
