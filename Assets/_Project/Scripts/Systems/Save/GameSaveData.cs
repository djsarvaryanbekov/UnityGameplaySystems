using System;
using System.Collections.Generic;

namespace Project.Systems.Save
{
    /// <summary>
    /// Top-level save envelope. Version field allows older saves to be detected.
    /// Blobs are stored as JSON strings keyed by SaveKey — each system owns the contents
    /// of its own blob; this layer never parses them.
    /// </summary>
    [Serializable]
    public sealed class GameSaveData
    {
        public int Version = 1;
        public string SavedAtUtc = DateTime.UtcNow.ToString("o");

        // Parallel arrays because Unity's JsonUtility cannot serialize Dictionary<string,string>.
        public List<string> Keys = new();
        public List<string> Blobs = new();

        public void Set(string key, string blob)
        {
            int i = Keys.IndexOf(key);
            if (i >= 0) { Blobs[i] = blob; return; }
            Keys.Add(key);
            Blobs.Add(blob);
        }

        public bool TryGet(string key, out string blob)
        {
            int i = Keys.IndexOf(key);
            if (i < 0) { blob = null; return false; }
            blob = Blobs[i];
            return true;
        }
    }
}
