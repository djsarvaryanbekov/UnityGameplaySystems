namespace Project.Systems.Ability
{
    public sealed class AbilityRuntime
    {
        public AbilityData Definition { get; }
        public float CooldownRemaining { get; set; }

        public AbilityRuntime(AbilityData def) { Definition = def; }
        public bool IsReady => CooldownRemaining <= 0f;
    }
}
