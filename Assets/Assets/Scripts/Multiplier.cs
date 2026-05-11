using UnityEngine;

public class Multiplier : MonoBehaviour
{
    [Header("Multiplier Settings")]
    [Tooltip("Giá trị nhân điểm (2x, 3x, 5x, etc.)")]
    [SerializeField] private float multiplierValue = 2f;

    [Tooltip("Lực đẩy máy bay lên cao khi thu thập")]
    [SerializeField] private float upwardForce = 10f;

    [Header("Visual Effects")]
    [Tooltip("Tốc độ quay của Multiplier")]
    [SerializeField] private float rotationSpeed = 50f;

    void Update()
    {
        // Quay Multiplier để tạo hiệu ứng thu hút
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    // Getter methods để FlyBet có thể lấy giá trị
    public float GetMultiplierValue()
    {
        return multiplierValue;
    }

    public float GetUpwardForce()
    {
        return upwardForce;
    }

    // Phương thức để destroy Multiplier sau khi thu thập
    public void Collect()
    {
        // Có thể thêm animation/sound effect ở đây
        Destroy(gameObject);
    }
}