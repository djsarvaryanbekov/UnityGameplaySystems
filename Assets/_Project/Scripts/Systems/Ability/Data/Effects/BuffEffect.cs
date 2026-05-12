using Project.Core.Stats;
using UnityEngine;

namespace Project.Systems.Ability
{
    [CreateAssetMenu(menuName = "Project/Abilities/Effects/Buff", fileName = "BuffEffect")]
    public sealed class BuffEffect : AbilityEffectData
    {
        [SerializeField] private StatType _stat = StatType.Attack;
        [SerializeField] private int _amount = 10;
        [SerializeField, Min(0.1f)] private float _duration = 5f;

        public override void Apply(AbilityContext ctx)
        {
            if (ctx.Stats == null || ctx.Caster == null) return;

            // Unique source token per cast => buffs stack independently and remove cleanly.
            var token = new object();
            ctx.Stats.AddModifier(token, new StatModifier { Stat = _stat, Amount = _amount });

            var runner = ctx.Caster.GetComponent<BuffRemovalRunner>();
            if (runner == null) runner = ctx.Caster.AddComponent<BuffRemovalRunner>();
            runner.ScheduleRemoval(ctx.Stats, token, _duration);
        }
    }

    /// <summary>
    /// MonoBehaviour helper for time-delayed modifier removal. SOs can't reliably run coroutines.
    /// </summary>
    public sealed class BuffRemovalRunner : MonoBehaviour
    {
        public void ScheduleRemoval(IPlayerStats stats, object source, float delay)
            => StartCoroutine(Remove(stats, source, delay));

        private System.Collections.IEnumerator Remove(IPlayerStats stats, object source, float delay)
        {
            yield return new WaitForSeconds(delay);
            stats.RemoveModifiersFromSource(source);
        }
    }
}
