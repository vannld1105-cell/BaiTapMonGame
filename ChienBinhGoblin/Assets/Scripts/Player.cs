using UnityEngine;
using UnityEngine.InputSystem;

// Gắn vào nhân vật chiến binh.
// WASD để di chuyển, Space để chém những goblin ở gần.
public class Player : MonoBehaviour
{
    public float tocDo = 5f;     // tốc độ chạy
    public int mau = 10;         // máu của chiến binh
    public float tamDanh = 2f;   // khoảng cách chém tới

    void Update()
    {
        Keyboard banPhim = Keyboard.current;
        if (banPhim == null) return;

        // 1. Di chuyển
        Vector3 huong = Vector3.zero;
        if (banPhim.wKey.isPressed) huong.z += 1;
        if (banPhim.sKey.isPressed) huong.z -= 1;
        if (banPhim.dKey.isPressed) huong.x += 1;
        if (banPhim.aKey.isPressed) huong.x -= 1;
        transform.position += huong.normalized * tocDo * Time.deltaTime;

        // Không cho chạy ra khỏi sân (sân rộng 20 x 20)
        Vector3 viTri = transform.position;
        viTri.x = Mathf.Clamp(viTri.x, -9.5f, 9.5f);
        viTri.z = Mathf.Clamp(viTri.z, -9.5f, 9.5f);
        transform.position = viTri;

        // 2. Chém
        if (banPhim.spaceKey.wasPressedThisFrame)
        {
            Chem();
        }
    }

    void Chem()
    {
        // Tìm mọi thứ nằm trong vòng tròn bán kính tamDanh quanh chiến binh
        Collider[] trungDon = Physics.OverlapSphere(transform.position, tamDanh);
        foreach (Collider vat in trungDon)
        {
            Goblin goblin = vat.GetComponent<Goblin>();
            if (goblin != null)
            {
                goblin.TruMau(1);
            }
        }
    }

    public void TruMau(int dame)
    {
        mau -= dame;
    }
}
