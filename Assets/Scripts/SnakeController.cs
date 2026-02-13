using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnakeController : MonoBehaviour
{
    public TMP_Text healthText;

    private Rigidbody2D rb;

    [Min(1)]
    public int StartPartNumber = 4;

    private int health = -1;

    private readonly float baseTimer = 1f;
    private float timer = -1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        timer = baseTimer;

        SetHealth(StartPartNumber);
    }

    private void Update()
    {
        if (transform.position.y >= 1980)
        {
            GlobalEvents.Invoke_OnWin();
            Destroy(gameObject);
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = baseTimer;
            GlobalEvents.AddScore(1);
        }
    }

    void FixedUpdate()
    {
        Vector2 forwardMove = 5f * Time.fixedDeltaTime * Vector2.up;

        float mouseX = Camera.main.ScreenToWorldPoint(Mouse.current.position.value).x;
        float targetX = Mathf.Clamp(mouseX, -2.5f, 2.5f);

        float newX = Mathf.Lerp(rb.position.x, targetX, 10f * Time.fixedDeltaTime);

        Vector2 newPos = new Vector2(newX, rb.position.y) + forwardMove;

        rb.MovePosition(newPos);
    }

    public void Damage()
    {
        SetHealth(health - 1);

        // This is intended, the player should die when taken a hit at 0 hp
        if (health < 0)
        {
            GlobalEvents.Invoke_OnDeath();
            Destroy(gameObject);
        }
    }

    private void SetHealth(int newHealth)
    {
        health = newHealth;
        healthText.text = health.ToString();
    }

    public void AddHealth(int toAdd)
    {
        SetHealth(health + toAdd);
    }
}
