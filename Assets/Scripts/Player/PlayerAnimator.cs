using UnityEngine;

namespace CyberStrike.Player
{
    /// <summary>
    /// Forwards controller state to the Animator. Expected parameters:
    /// - float  MoveSpeed      (0..1)
    /// - bool   IsGrounded
    /// - trigger Jump
    /// - trigger Dodge
    /// - trigger Fire
    /// - trigger Reload
    /// - bool   IsDead
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerInput input;
        [SerializeField] private PlayerHealth health;

        private Animator _anim;

        private static readonly int MoveSpeedId = Animator.StringToHash("MoveSpeed");
        private static readonly int GroundedId  = Animator.StringToHash("IsGrounded");
        private static readonly int JumpId      = Animator.StringToHash("Jump");
        private static readonly int DodgeId     = Animator.StringToHash("Dodge");
        private static readonly int FireId      = Animator.StringToHash("Fire");
        private static readonly int ReloadId    = Animator.StringToHash("Reload");
        private static readonly int DeadId      = Animator.StringToHash("IsDead");

        private bool _prevFire;

        private void Awake()
        {
            _anim = GetComponent<Animator>();
            if (controller == null) controller = GetComponentInParent<PlayerController>();
            if (input == null)      input = GetComponentInParent<PlayerInput>();
            if (health == null)     health = GetComponentInParent<PlayerHealth>();
        }

        private void Update()
        {
            if (_anim == null) return;

            float planarSpeed = controller != null
                ? new Vector3(controller.Velocity.x, 0, controller.Velocity.z).magnitude
                : 0f;
            _anim.SetFloat(MoveSpeedId, planarSpeed);
            _anim.SetBool(GroundedId, controller == null || controller.IsGrounded);
            _anim.SetBool(DeadId, health != null && health.IsDead);

            if (input != null)
            {
                if (input.IsFiring && !_prevFire) _anim.SetTrigger(FireId);
                _prevFire = input.IsFiring;
            }
        }

        public void TriggerJump()   => _anim?.SetTrigger(JumpId);
        public void TriggerDodge()  => _anim?.SetTrigger(DodgeId);
        public void TriggerReload() => _anim?.SetTrigger(ReloadId);
    }
}
