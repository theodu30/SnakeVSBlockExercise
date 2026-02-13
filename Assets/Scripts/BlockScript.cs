using TMPro;
using UnityEngine;

public class BlockScript : MonoBehaviour
{
    private SpriteRenderer sr;

    public TMP_Text healthText;

    private float baseHealth = 10;
    private float health = -1;

    private readonly float baseTimer = .05f;
    private float timer = -1f;
    private bool collided = false;

    private void Awake()
    {
        baseHealth = RandomExponentiel(5, 50, 6.0);

        timer = baseTimer;
        health = baseHealth;
        healthText.text = health.ToString();
        sr = GetComponent<SpriteRenderer>();

        SetColorOnHealth();
    }

    private void Update()
    {
        if (transform.position.y < Camera.main.transform.position.y - 10)
        {
            Destroy(gameObject);
            return;
        }

        if (health <= 0)
        {
            Destroy(gameObject);
            return;
        }

        if (collided)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                collided = false;
                timer = baseTimer;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collided && collision.collider.CompareTag("Player"))
        {
            collision.collider.GetComponent<SnakeController>().Damage();

            --health;
            healthText.text = health.ToString();
            SetColorOnHealth();
            timer = baseTimer;
            collided = true;

            GlobalEvents.AddScore(1);
        }
    }

    private void SetColorOnHealth()
    {
        sr.color = Color.HSVToRGB(health / baseHealth, 1, 1);
    }

    private int RandomExponentiel(int n1, int n2, double force)
    {
        System.Random rng = new();

        double u = rng.NextDouble();
        double biased = System.Math.Pow(u, force);
        return n1 + (int)System.Math.Floor((n2 - n1 + 1) * biased);
    }
}
