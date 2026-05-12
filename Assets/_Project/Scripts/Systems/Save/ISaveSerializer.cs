namespace Project.Systems.Save
{
    /// <summary>
    /// Turns a GameSaveData into a string and back. Decoupled from the provider so the
    /// on-disk format (JSON, binary, encrypted) can change without touching file IO.
    /// </summary>
    public interface ISaveSerializer
    {
        string Serialize(GameSaveData data);
        GameSaveData Deserialize(string payload);
    }
}
