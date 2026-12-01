using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Gắn vào một GameObject trống trong scene Game.
// Hiện máu, số goblin còn lại, và chuyển sang scene End khi thắng hoặc thua.
public class GameManager : MonoBehaviour
{
    public static bool thang = false;   // scene End đọc biến này để biết thắng hay thua

    public Player player;
    public Text textMau;
    public Text textGoblin;

    void Awake()
    {
        Goblin.soLuong = 0;   // đếm lại từ đầu mỗi lần vào scene
    }

    void Update()
    {
        textMau.text = "Máu: " + player.mau;
        textGoblin.text = "Goblin còn lại: " + Goblin.soLuong;

        if (player.mau <= 0)
        {
            thang = false;
            SceneManager.LoadScene("End");
        }
        else if (Goblin.soLuong == 0)
        {
            thang = true;
            SceneManager.LoadScene("End");
        }
    }
}
