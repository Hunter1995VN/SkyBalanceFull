using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    public Transform bg1;
    public Transform bg2;
    public float speed = 2f;

    private float width;

    void Start()
    {
        if (bg1 == null || bg2 == null)
        {
            Debug.LogError("Hãy kéo bg1 và bg2 vào Inspector!");
            return;
        }

        var sr = bg1.GetComponent<SpriteRenderer>();
        width = sr.bounds.size.x;

        bg2.position = new Vector3(bg1.position.x + width, bg2.position.y, bg2.position.z);
    }

    void Update()
    {
        // Move cả 2 tấm sang trái
        bg1.Translate(Vector3.left * speed * Time.deltaTime);
        bg2.Translate(Vector3.left * speed * Time.deltaTime);

        // Nếu bg1 ra khỏi màn hình (hết hẳn bên trái) -> đưa nó sang phải của bg2
        if (bg1.position.x <= bg2.position.x - width)
        {
            bg1.position = new Vector3(bg2.position.x + width, bg1.position.y, bg1.position.z);
            Swap();
        }
    }

    void Swap()
    {
        // đổi vai trò để lần sau check đúng tấm
        var temp = bg1;
        bg1 = bg2;
        bg2 = temp;
    }
}
