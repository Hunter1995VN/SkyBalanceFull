using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [Header("Cấu hình di chuyển")]
    [SerializeField] private float speed = 2f;         // Tốc độ di chuyển
    [SerializeField] private float distance = 5f;      // Khoảng cách di chuyển sang mỗi bên
    [SerializeField] private bool moveRightFirst = true; // Hướng di chuyển ban đầu

    private Vector3 startPos;
    private int direction;

    void Start()
    {
        startPos = transform.position;
        direction = moveRightFirst ? 1 : -1;
    }

    void Update()
    {
        
        // Hoặc dùng PingPong nếu muốn tốc độ đều
        float newX = startPos.x + Mathf.PingPong(Time.time * speed, distance * 2) - distance;
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
}