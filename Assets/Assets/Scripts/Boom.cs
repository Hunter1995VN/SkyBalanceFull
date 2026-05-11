using UnityEngine;

public class Boom : MonoBehaviour
{
    [Header("Boom Settings")]
    [Tooltip("Hệ số chia điểm (0.5 = chia đôi)")]
    [SerializeField] private float scoreMultiplier = 0.5f;

    [Tooltip("Lực đẩy máy bay xuống (giá trị dương)")]
    [SerializeField] private float downwardForce = 12f;

    [Header("Visual Effects")]
    [SerializeField] private float rotationSpeed = -50f;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    // ====== PUBLIC API ======
    public float GetScoreMultiplier()
    {
        return scoreMultiplier;
    }

    public float GetDownwardForce()
    {
        return downwardForce;
    }

    public void Explode()
    {
        Debug.Log("💥 BOOM EXPLODED");
        Destroy(gameObject);
    }
}
