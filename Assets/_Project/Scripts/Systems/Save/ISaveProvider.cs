namespace Project.Systems.Save
{
    /// <summary>
    /// Reads and writes raw save payloads. Implementations: JsonFileSaveProvider (default),
    /// PlayerPrefsSaveProvider, CloudSaveProvider, etc.
    /// </summary>
    public interface ISaveProvider
    {
        bool Exists(string slot);
        void Write(string slot, string payload);
        string Read(string slot);
    }
}
