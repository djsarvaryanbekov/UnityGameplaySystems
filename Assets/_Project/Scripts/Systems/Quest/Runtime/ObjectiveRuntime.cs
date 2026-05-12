using System;
using Project.Core.Events;

namespace Project.Systems.Quest
{
    /// <summary>
    /// Runtime tracker for one objective. Subscribes to the bus on Activate, unsubscribes on Deactivate.
    /// Subclasses store their handler delegate in a field so subscribe/unsubscribe match.
    /// </summary>
    public abstract class ObjectiveRuntime
    {
        protected readonly IEventBus Bus;
        public ObjectiveData Definition { get; }

        public int Current { get; protected set; }
        public abstract int Target { get; }
        public bool IsComplete => Current >= Target;

        public event Action OnProgressChanged;

        protected ObjectiveRuntime(ObjectiveData definition, IEventBus bus)
        {
            Definition = definition;
            Bus = bus;
        }

        public abstract void Activate();
        public abstract void Deactivate();

        protected void RaiseProgressChanged() => OnProgressChanged?.Invoke();

        public virtual int SnapshotProgress() => Current;
        public virtual void RestoreProgress(int progress) { Current = progress; RaiseProgressChanged(); }
    }
}
