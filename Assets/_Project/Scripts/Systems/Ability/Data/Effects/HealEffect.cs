using UnityEngine;

namespace Project.Systems.Ability
{
    [CreateAssetMenu(menuName = "Project/Abilities/Effects/Heal", fileName = "HealEffect")]
    public sealed class HealEffect : AbilityEffectData
    {
        [SerializeField, Min(1)] private int _amount = 25;

        public override void Apply(AbilityContext ctx)
        {
            if (ctx.Caster == null) return;
            // Find any IDamageable on the caster — uniform contract across player and other actors.
            var target = ctx.Caster.GetComponentInChildren<IDamageable>();
            if (target != null) target.Heal(_amount, ctx.Caster);
        }
    }
}
