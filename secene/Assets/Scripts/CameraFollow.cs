using UnityEngine;

namespace GoblinGame
{
    /// <summary>Camera nhìn chéo từ trên xuống và đi theo chiến binh.</summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 11f, -9f);
        public float smoothing = 8f;

        void LateUpdate()
        {
            if (!target) return;
            Vector3 desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        }
    }
}
