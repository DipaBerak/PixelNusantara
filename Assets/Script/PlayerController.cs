using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 4f;

    public Vector2 minBound = new Vector2(-4.8f, -4.22f);
    public Vector2 maxBound = new Vector2(4.8f, 4.22f);

    private Rigidbody2D rb;
    private Vector2 input;
    private Vector2 uiInput;

    private Vector2 startPosition;
    private Animator anim;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // keyboard
        Vector2 keyboardInput;
        keyboardInput.x = Input.GetAxisRaw("Horizontal");
        keyboardInput.y = Input.GetAxisRaw("Vertical");

        // PRIORITAS: UI > keyboard
        input = uiInput != Vector2.zero ? uiInput : keyboardInput;
        input = input.normalized;

        anim.SetBool("isMoving", input != Vector2.zero);
    }

    void FixedUpdate()
    {
        Vector2 targetPos = rb.position + input * moveSpeed * Time.fixedDeltaTime;

        targetPos.x = Mathf.Clamp(targetPos.x, minBound.x, maxBound.x);
        targetPos.y = Mathf.Clamp(targetPos.y, minBound.y, maxBound.y);

        rb.MovePosition(targetPos);
    }

    // ===== DIPANGGIL OLEH UI BUTTON =====
    public void MoveUp()    { uiInput = Vector2.up; }
    public void MoveDown()  { uiInput = Vector2.down; }
    public void MoveLeft()  { uiInput = Vector2.left; }
    public void MoveRight() { uiInput = Vector2.right; }

    public void StopMove()  { uiInput = Vector2.zero; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            ResetToStart();
        }
    }

    void ResetToStart()
    {
        rb.position = startPosition;
    }
}