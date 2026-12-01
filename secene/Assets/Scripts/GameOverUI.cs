using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GoblinGame
{
    /// <summary>Scene kết quả: hiện thắng hoặc thua kèm số liệu, có nút chơi lại và nút về menu.</summary>
    public class GameOverUI : MonoBehaviour
    {
        public Text titleText;
        public Text statsText;
        public string battleScene = "Battle";
        public string mainMenuScene = "MainMenu";

        void Start()
        {
            if (!GameResult.HasResult)
            {
                titleText.text = "KẾT QUẢ";
                statsText.text = "Chưa có trận đấu nào.";
                return;
            }

            if (GameResult.Won)
            {
                titleText.text = "CHIẾN THẮNG!";
                titleText.color = new Color(1f, 0.82f, 0.25f);
            }
            else
            {
                titleText.text = "THẤT BẠI";
                titleText.color = new Color(0.9f, 0.25f, 0.2f);
            }

            int seconds = Mathf.FloorToInt(GameResult.DurationSeconds);
            statsText.text =
                $"Goblin hạ gục: {GameResult.Kills}\n" +
                $"Đợt hoàn thành: {GameResult.WavesCleared}/{GameResult.TotalWaves}\n" +
                $"Thời gian: {seconds / 60:00}:{seconds % 60:00}";
        }

        public void PlayAgain()
        {
            SceneManager.LoadScene(battleScene);
        }

        public void BackToMenu()
        {
            SceneManager.LoadScene(mainMenuScene);
        }
    }
}
