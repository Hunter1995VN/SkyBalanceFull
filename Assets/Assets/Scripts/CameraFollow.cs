using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Kéo máy bay vào đây
    public float smoothSpeed = 0.125f; // Độ mượt (càng nhỏ càng mượt)
    public Vector3 offset = new Vector3(5, 0, -10); // Khoảng cách lệch (để nhìn về phía trước máy bay)

    void LateUpdate()
    {
        if (target != null)
        {
            // Vị trí mà camera muốn tới
            Vector3 desiredPosition = target.position + offset;
            // Di chuyển mượt mà từ vị trí hiện tại tới vị trí mong muốn
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }
}