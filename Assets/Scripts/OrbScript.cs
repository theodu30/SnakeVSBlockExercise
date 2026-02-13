using TMPro;
using UnityEngine;

public class OrbScript : MonoBehaviour
{
    public TMP_Text bonusText;

    private int bonus = 0;

    private void Awake()
    {
        bonus = Random.Range(1, 10);
        bonusText.text = bonus.ToString();
    }

    private void Update()
    {
        if (transform.position.y < Camera.main.transform.position.y - 10)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GlobalEvents.AddScore(bonus);

            collision.GetComponent<SnakeController>().AddHealth(bonus);
            Destroy(gameObject);
        }
    }
}
