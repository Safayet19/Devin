using UnityEngine;

namespace CyberStrike.Weapons
{
    /// <summary>
    /// Adds vertical + horizontal kick to the camera/weapon pivot each time
    /// the owning weapon fires. Driven externally (e.g. by the player
    /// controller when it calls <see cref="ApplyKick"/>).
    /// </summary>
    public class WeaponRecoil : MonoBehaviour
    {
        [SerializeField] private float returnSpeed = 8f;
        [SerializeField] private float snappiness = 12f;
        [SerializeField] private Vector3 maxKick = new Vector3(2.5f, 2f, 0f);

        private Vector3 _currentRotation;
        private Vector3 _targetRotation;

        public void ApplyKick(float strength)
        {
            _targetRotation += new Vector3(
                -Mathf.Abs(maxKick.x) * strength,
                Random.Range(-maxKick.y, maxKick.y) * strength,
                Random.Range(-maxKick.z, maxKick.z) * strength);
        }

        private void Update()
        {
            _targetRotation = Vector3.Lerp(_targetRotation, Vector3.zero, returnSpeed * Time.deltaTime);
            _currentRotation = Vector3.Slerp(_currentRotation, _targetRotation, snappiness * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(_currentRotation);
        }
    }
}
