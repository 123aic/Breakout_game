using System.Collections;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    public float size = 1.0f;
    public float speed = 5f;
    public float speedIncrease = 0.2f;

    public Sprite Explosion;
    public AudioSource source;
    public AudioClip explosionSound;
    public AudioClip boingSound;
    public BatBehaviour Bat;

    private Rigidbody2D rb;
    private bool isPlaying = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        LaunchBall();
    }

    void FixedUpdate()
    {
        if (!isPlaying) return;

        Vector2 velocity = rb.linearVelocity;

        // Prevent vertical movement
        if (Mathf.Abs(velocity.x) < 1f)
        {
            velocity.x = 2f * (velocity.x >= 0 ? 1 : -1);
        }

        // Maintain consistent speed
        rb.linearVelocity = velocity.normalized * speed;
    }

    void LaunchBall()
    {
        float launchAngle = Random.Range(-40f, 40f);

        Vector2 initialDirection = new Vector2(
            Mathf.Cos(launchAngle * Mathf.Deg2Rad),
            Mathf.Sin(launchAngle * Mathf.Deg2Rad)
        );

        rb.linearVelocity = Vector2.zero;
        isPlaying = true;

        rb.AddForce(initialDirection * speed,
            ForceMode2D.Impulse);
    }

    private void StopBall()
    {
        isPlaying = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isPlaying) return;

        if (collision.gameObject.CompareTag("Brick"))
        {
            collision.gameObject.GetComponent<SpriteRenderer>().sprite = Explosion;

            source.PlayOneShot(explosionSound);

            StartCoroutine(DestroyBrick(collision.gameObject));
        }

        else if (collision.gameObject.CompareTag("Boing"))
        {
            source.PlayOneShot(boingSound);
        }
    }

    IEnumerator DestroyBrick(GameObject brick)
    {
        yield return new WaitForSeconds(0.2f);

        Destroy(brick);
        Bat.IncreaseScore();

        Debug.Log("Destroyed brick: " + brick.name);
    }
}

