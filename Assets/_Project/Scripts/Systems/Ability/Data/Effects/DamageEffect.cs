using UnityEngine;

namespace Project.Systems.Ability
{
    [CreateAssetMenu(menuName = "Project/Abilities/Effects/Damage", fileName = "DamageEffect")]
    public sealed class DamageEffect : AbilityEffectData
    {
        [SerializeField, Min(1)] private int _amount = 30;
        [SerializeField] private float _range = 10f;
        [SerializeField] private LayerMask _hitMask = ~0;

        public override void Apply(AbilityContext ctx)
        {
            if (ctx.CameraTransform == null) return;

            if (Physics.Raycast(ctx.CameraTransform.position, ctx.CameraTransform.forward,
                                out var hit, _range, _hitMask, QueryTriggerInteraction.Collide))
            {
                var target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null) target.TakeDamage(_amount, ctx.Caster);
            }
        }
    }
}
