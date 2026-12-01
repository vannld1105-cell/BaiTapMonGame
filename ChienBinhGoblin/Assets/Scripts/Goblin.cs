using UnityEngine;

// Gắn vào goblin.
// Goblin chạy về phía chiến binh, đứng sát thì cứ mỗi giây đánh 1 lần.
public class Goblin : MonoBehaviour
{
    public static int soLuong = 0;   // số goblin còn sống (dùng chung cho mọi goblin)

    public float tocDo = 2f;
    public int mau = 3;
    public float thoiGianGiuaHaiDon = 1f;

    Transform player;
    float demGio = 0f;

    void Start()
    {
        soLuong++;
        player = GameObject.Find("Player").transform;
    }

    void Update()
    {
        // Vị trí cần đến: chỗ chiến binh, nhưng giữ nguyên độ cao của goblin
        Vector3 dich = player.position;
        dich.y = transform.position.y;

        float khoangCach = Vector3.Distance(transform.position, dich);
        if (khoangCach > 1.2f)
        {
            // Còn xa thì chạy lại gần
            transform.position = Vector3.MoveTowards(transform.position, dich, tocDo * Time.deltaTime);
        }
        else
        {
            // Đứng sát thì đánh
            demGio -= Time.deltaTime;
            if (demGio <= 0f)
            {
                player.GetComponent<Player>().TruMau(1);
                demGio = thoiGianGiuaHaiDon;
            }
        }
    }

    public void TruMau(int dame)
    {
        mau -= dame;

        // Bị chém thì văng ra sau một đoạn
        Vector3 huongBay = transform.position - player.position;
        huongBay.y = 0f;
        transform.position += huongBay.normalized * 1.5f;

        if (mau <= 0)
        {
            soLuong--;
            Destroy(gameObject);
        }
    }
}
