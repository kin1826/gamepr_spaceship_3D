using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 100f;
    public float strafeSpeed = 10f;
    public float liftSpeed = 10f;

    public float mouseSensitivity = 2f;
    public float rollAngle = 45f;
    public float rollSmooth = 5f;

    private Rigidbody rb;

    private float yaw;
    private float pitch;
    private float currentRoll;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

        Cursor.lockState = CursorLockMode.Locked;

        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void FixedUpdate()
    {
        float forward = Input.GetAxis("Vertical");   // W/S
        float horizontal = Input.GetAxis("Horizontal"); // A/D

        // 🚀 Tiến / lùi (theo hướng nhìn)
        Vector3 move = transform.forward * forward * moveSpeed;

        // ❗ STRAFE KHÔNG BỊ NGHIÊNG (dùng world right)
        Vector3 flatRight = Vector3.Cross(Vector3.up, transform.forward).normalized;
        move += flatRight * horizontal * strafeSpeed;

        // ⬆️⬇️ Bay lên xuống (world up)
        if (Input.GetKey(KeyCode.Space))
            move += Vector3.up * liftSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
            move += Vector3.down * liftSpeed;

        rb.linearVelocity = move;

        // 🎯 Roll có GIỚI HẠN
        float targetRoll = -horizontal * rollAngle;
        currentRoll = Mathf.Lerp(currentRoll, targetRoll, Time.fixedDeltaTime * rollSmooth);
    }

    void Update()
    {
        // 🖱️ Chuột điều khiển hướng
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 100f * Time.deltaTime;

        // Yaw (trục Y)
        yaw += mouseX;

        // Pitch (trục X)
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -80f, 80f);

        // ✈️ Rotation cuối cùng
        Quaternion yawRotation = Quaternion.Euler(0, yaw, 0);
        Quaternion pitchRotation = Quaternion.Euler(pitch, 0, 0);
        Quaternion rollRotation = Quaternion.Euler(0, 0, currentRoll);

        transform.rotation = yawRotation * pitchRotation * rollRotation;
    }
}