using UnityEngine;

public class PacuBotController : MonoBehaviour
{
    [Header("Speed")]
    public float baseSpeed = 3.8f;
    public float maxSpeed = 6.8f;

    [Header("Behavior")]
    public float changeInterval = 1.5f;
    public float variance = 1.2f;

    [Header("Catch Up")]
    public Transform player;
    public float catchUpDistance = 4f;
    public float catchUpBoost = 1.3f;

    private float currentSpeed;
    private float timer;

    private Animator anim;

    void Start()
    {
        currentSpeed = baseSpeed;
        timer = changeInterval;

        anim = GetComponent<Animator>();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            float delta = Random.Range(-variance, variance);
            currentSpeed = Mathf.Clamp(
                baseSpeed + delta,
                baseSpeed * 0.8f,
                maxSpeed
            );
            timer = changeInterval;
        }

        // Catch up logic
        if (player != null)
        {
            float dx = transform.position.x - player.position.x;
            if (dx > catchUpDistance)
            {
                currentSpeed = Mathf.Min(currentSpeed * catchUpBoost, maxSpeed);
            }
        }

        // Gerak ke kiri
        transform.Translate(Vector3.left * currentSpeed * Time.deltaTime);

        // === ANIMASI (INTI) ===
        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (anim == null) return;

        float normalizedSpeed = currentSpeed / maxSpeed;

        // Kirim ke animator
        anim.SetFloat("PaddleSpeed", normalizedSpeed);

        // Atur kecepatan animasi langsung
        anim.speed = Mathf.Lerp(0.8f, 1.8f, normalizedSpeed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            GameManagerPacu.Instance.Lose();
        }
    }
}
