using System.IO;
using UnityEngine;

namespace Project.Systems.Save
{
    /// <summary>
    /// Writes saves to Application.persistentDataPath/Saves/{slot}.json.
    /// Returns null on read errors rather than throwing.
    /// </summary>
    public sealed class JsonFileSaveProvider : ISaveProvider
    {
        private readonly string _root;

        public JsonFileSaveProvider()
        {
            _root = Path.Combine(Application.persistentDataPath, "Saves");
            if (!Directory.Exists(_root)) Directory.CreateDirectory(_root);
        }

        private string PathFor(string slot) => Path.Combine(_root, $"{slot}.json");

        public bool Exists(string slot) => File.Exists(PathFor(slot));

        public void Write(string slot, string payload) => File.WriteAllText(PathFor(slot), payload);

        public string Read(string slot)
        {
            var path = PathFor(slot);
            if (!File.Exists(path)) return null;
            try { return File.ReadAllText(path); }
            catch (System.Exception e) { Debug.LogError($"Save read failed: {e}"); return null; }
        }
    }
}
