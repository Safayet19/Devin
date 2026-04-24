using CyberStrike.Weapons;
using UnityEngine;

namespace CyberStrike.Player
{
    /// <summary>
    /// Third-person character controller for Android.
    /// Reads input from an <see cref="UI.Joystick"/> (movement) and a
    /// <see cref="UI.TouchLookArea"/> (camera look) via
    /// <see cref="PlayerInput"/>.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float runSpeed = 7f;
        [SerializeField] private float jumpSpeed = 6.5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float turnSmoothTime = 0.08f;

        [Header("Dodge")]
        [SerializeField] private float dodgeDistance = 4f;
        [SerializeField] private float dodgeDuration = 0.25f;
        [SerializeField] private float dodgeCooldown = 1.2f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private WeaponSwitcher weaponSwitcher;
        [SerializeField] private PlayerInput input;
        [SerializeField] private PlayerHealth health;

        private CharacterController _cc;
        private Vector3 _velocity;
        private float _turnVelocity;
        private bool _isDodging;
        private float _dodgeEndTime;
        private float _nextDodgeAllowedTime;

        public bool IsGrounded => _cc != null && _cc.isGrounded;
        public Vector3 Velocity => _velocity;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            if (cameraTransform == null && UnityEngine.Camera.main != null)
                cameraTransform = UnityEngine.Camera.main.transform;
            if (input == null) input = GetComponent<PlayerInput>();
            if (health == null) health = GetComponent<PlayerHealth>();
            if (weaponSwitcher == null) weaponSwitcher = GetComponentInChildren<WeaponSwitcher>();
        }

        private void Update()
        {
            if (health != null && health.IsDead) return;

            HandleMovement();
            HandleFireReload();
        }

        private void HandleMovement()
        {
            Vector2 move = input != null ? input.MoveAxis : Vector2.zero;
            bool wantJump = input != null && input.ConsumeJumpPressed();
            bool wantDodge = input != null && input.ConsumeDodgePressed();

            if (_isDodging && Time.time < _dodgeEndTime)
            {
                _cc.Move(transform.forward * (dodgeDistance / dodgeDuration) * Time.deltaTime);
                ApplyGravity();
                return;
            }
            _isDodging = false;

            // Convert stick input into world-space direction relative to camera yaw.
            Vector3 planarInput = new Vector3(move.x, 0f, move.y);
            float inputMag = Mathf.Clamp01(planarInput.magnitude);
            Vector3 moveDir = Vector3.zero;

            if (inputMag > 0.05f && cameraTransform != null)
            {
                float targetAngle = Mathf.Atan2(planarInput.x, planarInput.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
                float smoothed = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnVelocity, turnSmoothTime);
                transform.rotation = Quaternion.Euler(0f, smoothed, 0f);
                moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            }

            float speed = (input != null && input.IsRunning) ? runSpeed : walkSpeed;
            Vector3 horizontal = moveDir * speed * inputMag;

            // Jump
            if (wantJump && IsGrounded)
            {
                _velocity.y = jumpSpeed;
            }

            // Dodge
            if (wantDodge && Time.time >= _nextDodgeAllowedTime)
            {
                _isDodging = true;
                _dodgeEndTime = Time.time + dodgeDuration;
                _nextDodgeAllowedTime = Time.time + dodgeCooldown;
                if (inputMag > 0.05f) transform.forward = moveDir;
            }

            _cc.Move(horizontal * Time.deltaTime);
            ApplyGravity();
        }

        private void ApplyGravity()
        {
            if (IsGrounded && _velocity.y < 0f) _velocity.y = -2f;
            _velocity.y += gravity * Time.deltaTime;
            _cc.Move(new Vector3(0f, _velocity.y, 0f) * Time.deltaTime);
        }

        private void HandleFireReload()
        {
            if (weaponSwitcher == null || weaponSwitcher.Current == null || input == null) return;

            weaponSwitcher.Current.SetTriggerHeld(input.IsFiring);

            if (input.IsFiring && cameraTransform != null)
            {
                // Aim from the camera forward so the reticle matches what the
                // player sees even for a third-person rig.
                Vector3 origin = cameraTransform.position;
                Vector3 direction = cameraTransform.forward;
                weaponSwitcher.Current.TryFire(origin, direction);
            }

            if (input.ConsumeReloadPressed()) weaponSwitcher.Current.TryReload();
            if (input.ConsumeWeaponSwitchPressed()) weaponSwitcher.Next();
        }
    }
}
