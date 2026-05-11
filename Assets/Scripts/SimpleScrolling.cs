using UnityEngine;

public class SimpleScrolling : MonoBehaviour
{
    public float scrollSpeed = 0.1f; // Tỉ lệ trôi (ví dụ: 0.1)
    private MeshRenderer meshRenderer;
    private Transform camTransform;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        // Lấy vị trí của Camera chính
        camTransform = Camera.main.transform;
    }

    void Update()
    {
        // 1. Giữ cho Quad luôn bay theo Camera (Vị trí Object)
        // Giữ nguyên Y và Z của Quad, chỉ thay đổi X theo Camera
        transform.position = new Vector3(camTransform.position.x, transform.position.y, transform.position.z);

        // 2. Tạo hiệu ứng Parallax (Cuộn Texture bên trong)
        // Dùng vị trí X của Camera nhân với tốc độ trôi
        float offsetX = camTransform.position.x * scrollSpeed;

        Vector2 offset = new Vector2(offsetX, 0);
        meshRenderer.material.mainTextureOffset = offset;
    }
}