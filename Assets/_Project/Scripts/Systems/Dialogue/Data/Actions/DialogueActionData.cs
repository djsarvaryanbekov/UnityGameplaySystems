using UnityEngine;

namespace Project.Systems.Dialogue
{
    /// <summary>
    /// Abstract SO for choice consequences. Same strategy-via-SO pattern as ObjectiveData and AbilityEffectData.
    /// </summary>
    public abstract class DialogueActionData : ScriptableObject
    {
        public abstract void Execute(DialogueActionContext ctx);
    }
}
