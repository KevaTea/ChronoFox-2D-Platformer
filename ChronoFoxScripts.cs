using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// 1. Менеджер переключения времени суток (День / Ночь)
public class TimeShiftManager : MonoBehaviour
{
    public static TimeShiftManager Instance { get; private set; }
    public static event Action<bool> OnTimeChanged;

    [SerializeField] private float shiftCooldown = 0.5f;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Color dayBackground = new Color(0.55f, 0.82f, 0.95f);
    [SerializeField] private Color nightBackground = new Color(0.10f, 0.12f, 0.28f);

    private bool isDay = true;
    private float lastShiftTime = -10f;

    public bool IsDay => isDay;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ApplyVisualTheme();
        OnTimeChanged?.Invoke(isDay);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.LeftShift))
        {
            ToggleTime();
        }
    }

    public void ToggleTime()
    {
        if (Time.time - lastShiftTime < shiftCooldown) return;

        lastShiftTime = Time.time;
        isDay = !isDay;
        ApplyVisualTheme();
        OnTimeChanged?.Invoke(isDay);
    }

    private void ApplyVisualTheme()
    {
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = isDay ? dayBackground : nightBackground;
        }
    }
}

// 2. Платформа или препятствие, зависящее от времени суток
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class PhasePlatform : MonoBehaviour
{
    [SerializeField] private bool activeInDay = true;

    private Collider2D col;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable() => TimeShiftManager.OnTimeChanged += HandleTimeChanged;
    private void OnDisable() => TimeShiftManager.OnTimeChanged -= HandleTimeChanged;

    private void HandleTimeChanged(bool isDay)
    {
        bool isActive = (isDay == activeInDay);
        col.enabled = isActive;

        Color c = spriteRenderer.color;
        c.a = isActive ? 1f : 0.25f;
        spriteRenderer.color = c;
    }
}

// 3. Контроллер 2D-персонажа (лис Кай)
[RequireComponent(typeof(Rigidbody2D))]
public class FoxMovement2D : MonoBehaviour
{
    [Header("Движение и прыжки")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 13f;
    [SerializeField] private int maxJumps = 2;

    [Header("Проверка земли")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private float mobileInput;
    private int jumpsLeft;
    private Vector3 respawnPoint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position;
    }

    private void Update()
    {
        float kb = Input.GetAxisRaw("Horizontal");
        moveInput = Mathf.Abs(kb) > 0.01f ? kb : mobileInput;

        if (moveInput > 0.05f) transform.localScale = new Vector3(1f, 1f, 1f);
        else if (moveInput < -0.05f) transform.localScale = new Vector3(-1f, 1f, 1f);

        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        if (isGrounded && rb.velocity.y <= 0.1f)
        {
            jumpsLeft = maxJumps;
        }

        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    public void SetMobileInput(float dir) => mobileInput = dir;

    public void Jump()
    {
        if (jumpsLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpsLeft--;
        }
    }

    public void SetCheckpoint(Vector3 pos) => respawnPoint = pos;

    public void Respawn()
    {
        rb.velocity = Vector2.zero;
        transform.position = respawnPoint;
    }
}

// 4. Янтарный кристалл и прогресс уровня
[RequireComponent(typeof(Collider2D))]
public class CrystalCollectible : MonoBehaviour
{
    [SerializeField] private int points = 1;

    private void Awake() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<FoxMovement2D>() != null)
        {
            LevelProgress.Instance?.AddCrystal(points);
            Destroy(gameObject);
        }
    }
}

public class LevelProgress : MonoBehaviour
{
    public static LevelProgress Instance { get; private set; }
    [SerializeField] private Text crystalCounterText;

    private int crystals = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddCrystal(int count)
    {
        crystals += count;
        if (crystalCounterText != null)
            crystalCounterText.text = $"Кристаллы: {crystals}";
    }

    public void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(0);
    }
}
