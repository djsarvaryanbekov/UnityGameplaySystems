using System;
using System.Collections.Generic;

namespace Project.Systems.Save
{
    public sealed class SaveRegistry : ISaveRegistry
    {
        private readonly List<ISaveable> _list = new();
        public IReadOnlyList<ISaveable> All => _list;

        public void Register(ISaveable s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            if (string.IsNullOrEmpty(s.SaveKey))
                throw new ArgumentException("ISaveable.SaveKey must be non-empty.", nameof(s));
            if (!_list.Contains(s)) _list.Add(s);
        }

        public void Unregister(ISaveable s)
        {
            if (s != null) _list.Remove(s);
        }
    }
}
