using System.Collections.Generic;

namespace Project.Systems.Save
{
    public interface ISaveRegistry
    {
        void Register(ISaveable saveable);
        void Unregister(ISaveable saveable);
        IReadOnlyList<ISaveable> All { get; }
    }
}
