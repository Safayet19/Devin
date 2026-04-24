using CyberStrike.UI;
using UnityEngine;

namespace CyberStrike.Player
{
    /// <summary>
    /// Thin adapter between on-screen touch controls and the rest of the
    /// player systems. Reads from <see cref="Joystick"/> and
    /// <see cref="TouchLookArea"/> plus a set of simple UI buttons.
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private Joystick moveJoystick;
        [SerializeField] private TouchLookArea lookArea;

        [Header("Button state (driven by UI events)")]
        [SerializeField] private bool fireHeld;
        [SerializeField] private bool runHeld;

        private bool _jumpQueued;
        private bool _reloadQueued;
        private bool _weaponSwitchQueued;
        private bool _dodgeQueued;

        public Vector2 MoveAxis => moveJoystick != null ? moveJoystick.Value : Vector2.zero;
        public Vector2 LookDelta => lookArea != null ? lookArea.ConsumeDelta() : Vector2.zero;
        public bool IsFiring => fireHeld;
        public bool IsRunning => runHeld;

        // -------- Setters for UI buttons ----------------------------------
        public void SetFireHeld(bool v) => fireHeld = v;
        public void SetRunHeld(bool v) => runHeld = v;

        public void QueueJump()           => _jumpQueued = true;
        public void QueueReload()         => _reloadQueued = true;
        public void QueueWeaponSwitch()   => _weaponSwitchQueued = true;
        public void QueueDodge()          => _dodgeQueued = true;

        public bool ConsumeJumpPressed()
        {
            bool v = _jumpQueued; _jumpQueued = false; return v;
        }
        public bool ConsumeReloadPressed()
        {
            bool v = _reloadQueued; _reloadQueued = false; return v;
        }
        public bool ConsumeWeaponSwitchPressed()
        {
            bool v = _weaponSwitchQueued; _weaponSwitchQueued = false; return v;
        }
        public bool ConsumeDodgePressed()
        {
            bool v = _dodgeQueued; _dodgeQueued = false; return v;
        }
    }
}
