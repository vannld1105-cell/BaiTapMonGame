using UnityEngine;
using UnityEngine.SceneManagement;

// Dùng cho các nút bấm: ở ô OnClick của Button chọn hàm ChuyenScene
// rồi gõ tên scene muốn chuyển tới (Menu, Game hoặc End).
public class SceneLoader : MonoBehaviour
{
    public void ChuyenScene(string tenScene)
    {
        SceneManager.LoadScene(tenScene);
    }
}
