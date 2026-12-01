using UnityEngine;
using UnityEngine.SceneManagement;

namespace GoblinGame
{
    /// <summary>Hai nút ở scene bắt đầu.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        public string battleScene = "Battle";

        public void Play()
        {
            SceneManager.LoadScene(battleScene);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
