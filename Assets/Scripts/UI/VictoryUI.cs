using CyberStrike.Core;
using UnityEngine;

namespace CyberStrike.UI
{
    public class VictoryUI : MonoBehaviour
    {
        public void OnNextLevelButton() => GameManager.Instance?.NextLevel();
        public void OnMainMenuButton()  => GameManager.Instance?.ReturnToMainMenu();
    }
}
