using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Thư viện để nhận tín hiệu từ bàn phím/tay cầm mới
using UnityEngine.UI; // Thư viện để điều khiển các thành phần giao diện (Text, Slider, Image)

public class DrivePlane : MonoBehaviour
{
    // --- CÁC MANAGER QUẢN LÝ TRẠNG THÁI GAME ---
    [SerializeField] private GameOverManager gameOverManager; // Gọi bảng thua cuộc
    [SerializeField] private GameWinManager gameWinManager;   // Gọi bảng chiến thắng

    [Header("Movement")] // Nhóm thông số di chuyển
    [SerializeField] private float speed = 10f;       // Tốc độ bay ngang
    [SerializeField] private float liftForce = 8f;   // Lực nâng khi bay lên

    [Header("Warning & Death")] // Nhóm thông số khi gặp nguy hiểm
    [SerializeField] private float warningDuration = 2.5f; // Thời gian trụ được trong vùng cấm
    [SerializeField] private float shakeIntensity = 4f;   // Độ rung khi sắp nổ

    [Header("Score")] // Nhóm thông số điểm số
    [SerializeField] private float currentScore = 100f;      // Điểm hiện tại
    [SerializeField] private Text scoreText;                 // Chữ hiển thị điểm trên màn hình
    [SerializeField] private float requiredScoreToWin = 500f; // Điểm cần thiết để thắng

    [Header("Multiplier Settings")]
    [SerializeField] private float forceMultiplier = 1f; // Hệ số nhân lực đẩy

    [Header("Your Health Task")] // Nhóm thông số máu
    [SerializeField] private float maxHealth = 100f;      // Máu tối đa
    [SerializeField][Range(0f, 100f)] private float BombDamge = 20f; // Sát thương khi trúng bom
    [Range(0f, 100f)][SerializeField] private float MulHealthPoint = 10f; // Máu hồi khi ăn vật phẩm
    [SerializeField] private Slider healthSlider;        // Thanh máu UI

    [Header("Fuel System")] // Nhóm thông số xăng
    [SerializeField] private Slider fuelSlider;      // Thanh xăng UI
    [SerializeField] private float maxFuel = 100f;    // Xăng tối đa
    [Range(1f, 20f)][SerializeField] private float fuelBurnRate = 5f; // Tốc độ tiêu thụ xăng
    [SerializeField] private float fuelRefillAmount = 25f; // Lượng xăng hồi lại (nếu có)

    [Header("Health Warning UI")] // Hiệu ứng đỏ màn hình khi sắp chết
    [SerializeField] private float warningThreshold = 30f; // Ngưỡng máu yếu (30%)
    [SerializeField] private float pulseSpeed = 5f;        // Tốc độ chớp tắt của màu đỏ
    [SerializeField] private Image healthWarningOverlay;   // Tấm ảnh màu đỏ che màn hình

    [Header("Camera Shake Settings")] // Nhóm thông số rung Camera khi trúng bom
    [Range(0f, 1f)][SerializeField] private float hitShakeMagnitude = 0.2f; // Độ mạnh của cú rung
    [Range(0.05f, 0.5f)][SerializeField] private float hitShakeDuration = 0.15f; // Thời gian rung

    [Header("Audio Settings")] // Nhóm thông số âm thanh
    [SerializeField] private AudioSource audioSource;   
    [SerializeField] private AudioClip multiplierClip;  
    [SerializeField] private AudioClip boomClip;        
    [SerializeField] private AudioClip deathClip;       
    [SerializeField] private AudioClip landClip;        

    // --- CÁC BIẾN NỘI BỘ (PRIVATE) ---
    private Animator anim;          // Điều khiển hoạt ảnh máy bay
    private float currentHealth;    // Máu hiện tại
    private float currentFuel;      // Xăng hiện tại
    private Rigidbody2D rb;         // Xử lý vật lý 2D
    private Vector2 moveInput;      // Lưu hướng di chuyển từ phím bấm

    private bool isDead = false;    // Đã chết chưa?
    private bool isLanded = false;  // Đã hạ cánh chưa?
    private bool isWarning = false; // Đang ở vùng nguy hiểm không?
    private float warningTimer = 0f; // Đếm thời gian ở vùng nguy hiểm
    private bool isBoosting = false; // Đang được đẩy lên bởi vật phẩm không?

    private Vector3 originPos;       // Lưu vị trí gốc của Camera để trả về sau khi rung
    private Coroutine shakeCoroutine; // Quản lý hàm rung Camera

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Tự động lấy Rigidbody từ đối tượng
        anim = GetComponent<Animator>();   // Tự động lấy Animator

        // Nếu quên kéo AudioSource vào Inspector, code sẽ tự đi tìm trên máy bay
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        // Lưu lại vị trí Camera để sau này rung xong còn biết đường quay về
        if (Camera.main != null) originPos = Camera.main.transform.position;

        rb.freezeRotation = true; // Không cho máy bay tự xoay vòng vòng khi va chạm
        UpdateScoreUI();          // Cập nhật điểm lên màn hình lúc mới vào

        // Khởi tạo Máu
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        // Khởi tạo Xăng
        currentFuel = maxFuel;
        if (fuelSlider != null)
        {
            fuelSlider.maxValue = maxFuel;
            fuelSlider.value = currentFuel;
        }
    }

    void Update()
    {
        HandleHealthWarning(); // Luôn kiểm tra để chớp tắt màn hình đỏ nếu máu yếu

        // Nếu còn sống và chưa hạ cánh thì mới trừ xăng
        if (!isDead && !isLanded)
        {
            currentFuel -= fuelBurnRate * Time.deltaTime; // Giảm xăng theo thời gian thực
            if (fuelSlider != null) fuelSlider.value = currentFuel;

            if (currentFuel <= 0) TriggerDeath(); // Hết xăng là nổ
        }
    }

    // Hàm làm đỏ màn hình khi máu thấp
    private void HandleHealthWarning()
    {
        if (healthWarningOverlay == null || isDead)
        {
            if (healthWarningOverlay != null) healthWarningOverlay.color = Color.clear;
            return;
        }

        if (currentHealth <= warningThreshold)
        {
            // Dùng hàm Sin để tạo hiệu ứng mờ dần - rõ dần (nhịp đập)
            float alpha = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f * 0.4f;
            healthWarningOverlay.color = new Color(1f, 0f, 0f, alpha);
        }
        else
        {
            healthWarningOverlay.color = Color.clear; // Máu đầy thì xóa màu đỏ
        }
    }

    // Nhận tín hiệu từ Keyboard (Input System)
    public void OnMove(InputValue value)
    {
        if (!isDead && !isLanded)
        {
            moveInput = value.Get<Vector2>(); // Lấy trục X và Y từ phím mũi tên/WASD
            if (anim != null)
            {
                // Nếu đang di chuyển thì bật hoạt ảnh bay
                anim.SetBool("isFlying", moveInput.magnitude > 0.1f);
            }
        }
        else
        {
            moveInput = Vector2.zero; // Chết rồi thì không nhận nút nữa
        }
    }

    void FixedUpdate() // Xử lý vật lý (mượt mà hơn Update)
    {
        if (isDead || isLanded)
        {
            rb.linearVelocity = Vector2.zero; // Chết hoặc hạ cánh thì dừng đứng máy bay
            return;
        }

        // Di chuyển: Chỉ cho phép tiến về phía trước (X > 0), không cho lùi
        float moveX = Mathf.Max(0, moveInput.x * speed);
        float moveY = rb.linearVelocity.y;

        // Bay lên/xuống dựa vào nút nhấn
        if (!isBoosting && Mathf.Abs(moveInput.y) > 0.1f)
        {
            moveY = moveInput.y * liftForce;
        }

        rb.linearVelocity = new Vector2(moveX, moveY);

        // Hiệu ứng xoay đầu máy bay (ngóc lên 20 độ, chúi xuống -20 độ)
        float targetAngle = moveInput.y * 20f;

        if (isWarning) // Nếu đang ở vùng cấm (Limit)
        {
            warningTimer += Time.fixedDeltaTime;
            float smooth = Mathf.LerpAngle(rb.rotation, targetAngle, Time.fixedDeltaTime * 5f);
            float shake = Mathf.Sin(Time.time * 50f) * shakeIntensity; // Rung lắc máy bay
            rb.MoveRotation(smooth + shake);

            if (warningTimer >= warningDuration) TriggerDeath(); // Ở quá lâu là nổ
        }
        else
        {
            // Xoay mượt mà theo hướng bay
            rb.MoveRotation(Mathf.LerpAngle(rb.rotation, targetAngle, Time.fixedDeltaTime * 5f));
            warningTimer = 0f;
        }
    }

    // XỬ LÝ VA CHẠM VẬT THỂ
    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Chạm Thuyền (Đích đến)
        if (other.CompareTag("Ship"))
        {
            isLanded = true;
            rb.linearVelocity = Vector2.zero;// Dừng chuyẻn động ngay lập tức
            rb.angularVelocity = 0f;// Dừng xoay
            rb.simulated = false; // Tắt vật lý để máy bay đứng yên trên tàu

            if (anim != null) anim.SetBool("isFlying", false);
            if (audioSource != null && landClip != null) audioSource.PlayOneShot(landClip);

            // Kiểm tra đủ điểm để thắng hay là thua
            if (currentScore >= requiredScoreToWin)
            {
                if (gameWinManager != null) gameWinManager.GameWin(currentScore);
            }
            else
            {
                if (gameOverManager != null) gameOverManager.ShowGameOver(currentScore);
            }
        }

        // 2. Chạm Vật phẩm nhân điểm (Multiplier)
        if (other.CompareTag("Multiplier"))
        {
            Multiplier m = other.GetComponent<Multiplier>();
            if (m != null) CollectMultiplier(m);
        }

        // 3. Chạm Bom (Boom)
        if (other.CompareTag("Boom"))
        {
            Boom b = other.GetComponent<Boom>();
            if (b != null) HitBoom(b);
        }

        // 4. Chạm vùng chết (Biển)
        if (other.CompareTag("Death")) TriggerDeath();

        // 5. Chạm Chìa khóa (nếu có)
        if (other.CompareTag("Key"))
        {
            if (gameWinManager != null)
            {
                gameWinManager.GameWin(currentScore);
                Destroy(other.gameObject);
            }
        }
    }

    // Khi bay ra khỏi vùng giới hạn
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Limit")) isWarning = false;
    }

    // Khi đang nằm trong vùng giới hạn
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Limit")) isWarning = true;
    }

    // HÀM XỬ LÝ KHI ĂN ĐIỂM
    void CollectMultiplier(Multiplier m)
    {
        if (audioSource != null && multiplierClip != null) audioSource.PlayOneShot(multiplierClip);

        currentScore *= m.GetMultiplierValue(); // Nhân điểm
        UpdateScoreUI();

        float force = m.GetUpwardForce() * forceMultiplier;
        isBoosting = true;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse); // Đẩy máy bay lên cao

        Invoke(nameof(EndBoost), 0.15f); // Sau 0.15 giây thì trả lại quyền điều khiển
        UpdateHealth(MulHealthPoint);    // Hồi máu
        m.Collect();                     // Biến mất vật phẩm
    }

    void EndBoost() { isBoosting = false; }

    // HÀM XỬ LÝ KHI TRÚNG BOM
    void HitBoom(Boom b)
    {
        if (audioSource != null && boomClip != null) audioSource.PlayOneShot(boomClip);

        currentScore *= b.GetScoreMultiplier(); // Bị trừ điểm
        if (currentScore < 0) currentScore = 0;
        UpdateScoreUI();

        rb.AddForce(Vector2.down * b.GetDownwardForce(), ForceMode2D.Impulse); // Bị đẩy rơi xuống
        UpdateHealth(-BombDamge); // Trừ máu

        if (!isDead) // Nếu chưa chết thì rung màn hình
        {
            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ShakeCam());
        }
        b.Explode(); // Tạo hiệu ứng nổ bom
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore:F0}";
    }

    // HÀM CẬP NHẬT MÁU
    private void UpdateHealth(float amount)
    {
        if (isDead) return;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Đảm bảo máu không vượt quá giới hạn
        if (healthSlider != null) healthSlider.value = currentHealth;
        if (currentHealth <= 0) TriggerDeath(); // Hết máu là nổ
    }

    // HÀM KHI CHẾT
    void TriggerDeath()
    {
        if (isDead) return;
        isDead = true;

        if (audioSource != null && deathClip != null) audioSource.PlayOneShot(deathClip);

        //animation nổ máy bay
        if (anim != null) anim.SetTrigger("Die"); // Chạy hiệu ứng nổ
        if (healthSlider != null) healthSlider.value = 0;
        currentHealth = 0;

        if (gameOverManager != null) gameOverManager.ShowGameOver(currentScore); // Hiện bảng Game Over
    }

    // HÀM RUNG CAMERA (CHẠY SONG SONG)
    IEnumerator ShakeCam()
    {
        float elapsed = 0f;
        while (elapsed < hitShakeDuration)
        {
            // Lấy một vị trí ngẫu nhiên trong vòng tròn nhỏ quanh Camera
            Vector2 shakeOffset = Random.insideUnitCircle * hitShakeMagnitude;
            Camera.main.transform.position = new Vector3(originPos.x + shakeOffset.x, originPos.y + shakeOffset.y, originPos.z);
            elapsed += Time.deltaTime;
            yield return null; // Đợi đến khung hình tiếp theo
        }
        Camera.main.transform.position = originPos; // Rung xong trả Camera về chỗ cũ
    }
}