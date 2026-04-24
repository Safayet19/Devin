using UnityEngine;

namespace CyberStrike.Enemies.EnemyTypes
{
    /// <summary>
    /// Tag component. Gameplay uses EnemyData/archetype to drive behaviour,
    /// but having a concrete component makes it easy to filter in the Editor
    /// and adds a place for type-specific overrides.
    /// </summary>
    public class MeleeRobot : MonoBehaviour { }
}
