using System;
using UnityEngine;

namespace Project.Systems.Ability
{
    public interface IAbilityService
    {
        event Action<AbilityData> OnAbilityUsed;
        event Action<AbilityData, float> OnCooldownTick;

        bool TryActivate(AbilityData ability, GameObject caster);
        float GetCooldownRemaining(AbilityData ability);
        void Tick(float deltaTime);
    }
}
