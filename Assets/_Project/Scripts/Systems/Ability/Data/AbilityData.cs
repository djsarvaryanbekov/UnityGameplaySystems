using Project.Core.Common;
using UnityEngine;

namespace Project.Systems.Ability
{
    [CreateAssetMenu(menuName = "Project/Abilities/Ability", fileName = "NewAbility")]
    public sealed class AbilityData : ScriptableObject
    {
        [SerializeField] private SerializableGuid _id;
        [SerializeField] private string _displayName = "New Ability";
        [TextArea, SerializeField] private string _description;
        [SerializeField] private Sprite _icon;

        [SerializeField] private ResourceType _costType = ResourceType.Mana;
        [SerializeField, Min(0)] private int _cost = 20;
        [SerializeField, Min(0)] private float _cooldown = 2f;

        [SerializeField] private AbilityTargetType _targetType = AbilityTargetType.Self;
        [SerializeField] private AbilityEffectData[] _effects;

        public SerializableGuid Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public ResourceType CostType => _costType;
        public int Cost => _cost;
        public float Cooldown => _cooldown;
        public AbilityTargetType TargetType => _targetType;
        public AbilityEffectData[] Effects => _effects;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_id.Equals(default))
            {
                _id = SerializableGuid.NewGuid();
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif
    }
}
