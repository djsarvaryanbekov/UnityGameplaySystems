using UnityEngine;

namespace Project.Systems.Save
{
    public sealed class JsonSaveSerializer : ISaveSerializer
    {
        public string Serialize(GameSaveData data) => JsonUtility.ToJson(data, prettyPrint: true);

        public GameSaveData Deserialize(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return null;
            return JsonUtility.FromJson<GameSaveData>(payload);
        }
    }
}
