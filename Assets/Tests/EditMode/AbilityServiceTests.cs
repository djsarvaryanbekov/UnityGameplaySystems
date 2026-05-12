using NUnit.Framework;
using Project.Core.Events;
using Project.Core.Stats;
using Project.Systems.Ability;
using UnityEngine;

namespace Project.Tests.EditMode
{
    public class AbilityServiceTests
    {
        // Hand-rolled IPlayerStats fake. Demonstrates the value of interface-driven dependencies:
        // we test AbilityService in pure C# without a scene.
        private sealed class FakeStats : IPlayerStats
        {
            public int Mana = 100, Max = 100;
            public int CurrentMana => Mana;
            int IPlayerStats.MaxMana => Max;
            public event System.Action<StatType> OnChanged;
            public event System.Action<int, int> OnManaChanged;
            public int GetValue(StatType _) => 0;
            public void AddModifier(object source, StatModifier mod) => OnChanged?.Invoke(mod.Stat);
            public void RemoveModifiersFromSource(object source) { }
            public bool TrySpendMana(int amount)
            {
                if (Mana < amount) return false;
                Mana -= amount;
                OnManaChanged?.Invoke(Mana, Max);
                return true;
            }
            public void RestoreMana(int amount) => Mana = Mathf.Min(Max, Mana + amount);
        }

        private AbilityData _ability;
        private GameObject _caster;
        private AbilityService _service;
        private FakeStats _stats;
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _ability = ScriptableObject.CreateInstance<AbilityData>();
            SetAbilityFields(_ability, cost: 20, cooldown: 5f);

            _stats = new FakeStats();
            _bus = new EventBus();
            _caster = new GameObject("Caster");
            _service = new AbilityService(_stats, inventory: null, _bus, registry: null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_ability);
            Object.DestroyImmediate(_caster);
        }

        [Test]
        public void TryActivate_SpendsManaAndStartsCooldown()
        {
            bool used = _service.TryActivate(_ability, _caster);
            Assert.IsTrue(used);
            Assert.AreEqual(80, _stats.CurrentMana);
            Assert.AreEqual(5f, _service.GetCooldownRemaining(_ability), 0.0001f);
        }

        [Test]
        public void TryActivate_DuringCooldown_Fails()
        {
            _service.TryActivate(_ability, _caster);
            bool secondUse = _service.TryActivate(_ability, _caster);
            Assert.IsFalse(secondUse);
            Assert.AreEqual(80, _stats.CurrentMana);
        }

        [Test]
        public void TryActivate_NoMana_Fails()
        {
            _stats.Mana = 5;
            bool used = _service.TryActivate(_ability, _caster);
            Assert.IsFalse(used);
            Assert.AreEqual(5, _stats.CurrentMana);
        }

        [Test]
        public void Tick_AdvancesCooldown()
        {
            _service.TryActivate(_ability, _caster);
            _service.Tick(2f);
            Assert.AreEqual(3f, _service.GetCooldownRemaining(_ability), 0.0001f);
        }

        [Test]
        public void TryActivate_AfterCooldownExpires_Succeeds()
        {
            _service.TryActivate(_ability, _caster);
            _service.Tick(10f);
            bool used = _service.TryActivate(_ability, _caster);
            Assert.IsTrue(used);
        }

        [Test]
        public void TryActivate_PublishesAbilityUsedEvent()
        {
            AbilityData received = null;
            _bus.Subscribe<AbilityUsedEvent>(e => received = e.Ability);
            _service.TryActivate(_ability, _caster);
            Assert.AreSame(_ability, received);
        }

        private static void SetAbilityFields(AbilityData a, int cost, float cooldown)
        {
            var t = typeof(AbilityData);
            var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            t.GetField("_cost", bf).SetValue(a, cost);
            t.GetField("_cooldown", bf).SetValue(a, cooldown);
            t.GetField("_costType", bf).SetValue(a, ResourceType.Mana);
        }
    }
}
