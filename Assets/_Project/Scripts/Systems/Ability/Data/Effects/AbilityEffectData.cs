using UnityEngine;

namespace Project.Systems.Ability
{
    /// <summary>
    /// Abstract effect SO. Same strategy-via-SO pattern as ObjectiveData and DialogueActionData.
    /// </summary>
    public abstract class AbilityEffectData : ScriptableObject
    {
        public abstract void Apply(AbilityContext ctx);
    }
}
