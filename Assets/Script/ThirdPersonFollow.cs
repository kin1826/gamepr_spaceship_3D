using UnityEngine;

public class ThirdPersonFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3, -8);
    public float smoothSpeed = 20f;

    void LateUpdate()
    {
        // 📍 Vị trí phía sau tàu (chỉ lấy hướng forward, bỏ nghiêng)
        Vector3 flatForward = target.forward;
        flatForward.y = 0;
        flatForward.Normalize();

        Vector3 desiredPosition = target.position - flatForward * offset.z + Vector3.up * offset.y;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 🎯 Nhìn vào tàu nhưng KHÔNG nghiêng
        Vector3 lookDir = target.position - transform.position;
        lookDir.y = 0; // ❗ bỏ nghiêng

        if (lookDir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(lookDir);
        }
    }
}