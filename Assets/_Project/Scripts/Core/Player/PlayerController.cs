using Project.Core.Input;
using Project.Systems.Save;
using UnityEngine;

namespace Project.Core.Player
{
    /// <summary>
    /// Movement only. PlayerController knows nothing about gameplay systems.
    /// Interaction, inventory toggling, hotbar etc. live in their own MonoBehaviours
    /// that also read from IInputProvider. This is the rule that keeps the player clean.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour, ISaveable
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _lookSensitivity = 2f;
        [SerializeField] private Transform _cameraPivot;

        private CharacterController _cc;
        private IInputProvider _input;
        private float _pitch;

        public string SaveKey => "player";

        private void Awake() => _cc = GetComponent<CharacterController>();

        public void Initialize(IInputProvider input) => _input = input;

        private void Start()
        {
            if (_input == null && ServiceLocator.TryGet<IInputProvider>(out var fromLocator))
                _input = fromLocator;
        }

        private void Update()
        {
            if (_input == null) return;

            var m = _input.MoveAxis;
            var move = transform.right * m.x + transform.forward * m.y;
            _cc.SimpleMove(move * _moveSpeed);

            var l = _input.LookAxis * _lookSensitivity;
            transform.Rotate(0f, l.x, 0f);
            if (_cameraPivot != null)
            {
                _pitch = Mathf.Clamp(_pitch - l.y, -80f, 80f);
                _cameraPivot.localEulerAngles = new Vector3(_pitch, 0f, 0f);
            }
        }

        public object CaptureState() => new PlayerSaveData
        {
            Position = transform.position,
            EulerAngles = transform.eulerAngles
        };

        public void RestoreState(object state)
        {
            if (state is string json && !string.IsNullOrEmpty(json))
            {
                var dto = JsonUtility.FromJson<PlayerSaveData>(json);
                if (dto == null) return;
                _cc.enabled = false;
                transform.position = dto.Position;
                transform.eulerAngles = dto.EulerAngles;
                _cc.enabled = true;
            }
        }
    }
}
