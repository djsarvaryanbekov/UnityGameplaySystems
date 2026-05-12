namespace Project.Systems.Save
{
    /// <summary>
    /// Anything with state worth persisting. Each implementer defines its own DTO and
    /// owns the (de)serialization of its own data. The save coordinator never inspects
    /// the contents — CaptureState returns an opaque object.
    /// </summary>
    public interface ISaveable
    {
        /// <summary>Stable key used in the save file. Must be unique across the project.</summary>
        string SaveKey { get; }

        /// <summary>Return a serializable DTO (or null if nothing to save).</summary>
        object CaptureState();

        /// <summary>
        /// Restore from a previously captured state. The Save service passes the inner JSON
        /// blob as a string; the implementer parses it into its own DTO type via JsonUtility.
        /// </summary>
        void RestoreState(object state);
    }
}
