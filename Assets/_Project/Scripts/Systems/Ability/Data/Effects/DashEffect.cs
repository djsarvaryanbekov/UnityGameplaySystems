using UnityEngine;

namespace Project.Systems.Ability
{
    [CreateAssetMenu(menuName = "Project/Abilities/Effects/Dash", fileName = "DashEffect")]
    public sealed class DashEffect : AbilityEffectData
    {
        [SerializeField] private float _distance = 5f;
        [SerializeField] private LayerMask _obstacles = ~0;

        public override void Apply(AbilityContext ctx)
        {
            if (ctx.CasterTransform == null) return;

            var origin = ctx.CasterTransform.position;
            var direction = ctx.CasterTransform.forward;

            float radius = 0.4f;
            float maxDist = _distance;
            if (Physics.SphereCast(origin, radius, direction, out var hit, _distance, _obstacles, QueryTriggerInteraction.Ignore))
                maxDist = Mathf.Max(0, hit.distance - radius);

            var cc = ctx.Caster.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                ctx.CasterTransform.position = origin + direction * maxDist;
                cc.enabled = true;
            }
            else
            {
                ctx.CasterTransform.position = origin + direction * maxDist;
            }
        }
    }
}
