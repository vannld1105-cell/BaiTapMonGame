using UnityEngine;
using UnityEngine.UI;

// Gắn vào scene End: hiện chữ thắng hoặc thua.
public class EndScreen : MonoBehaviour
{
    public Text textKetQua;

    void Start()
    {
        if (GameManager.thang)
        {
            textKetQua.text = "BẠN ĐÃ THẮNG!";
            textKetQua.color = Color.yellow;
        }
        else
        {
            textKetQua.text = "BẠN ĐÃ THUA!";
            textKetQua.color = Color.red;
        }
    }
}
