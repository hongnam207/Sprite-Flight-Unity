using UnityEngine;

public class Obstacle : MonoBehaviour
{
    float minSize = 2f;
    float maxSize = 5f;
    float minspeed = 50f;
    float maxspeed = 200f;
    public float maxSpinSpeed = 10f;
    public GameObject smallExplosionEffect;
    public float Timer;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float randomsize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomsize, randomsize, 1);
        rb = GetComponent<Rigidbody2D>();
        float randomSpeed = Random.Range(minspeed, maxspeed) * randomsize;
        Vector2 RandomDirection = Random.insideUnitCircle;
        rb.AddForce(RandomDirection * randomSpeed);
        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomTorque);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxspeed);

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 contactPoint = collision.GetContact(0).point;
        GameObject bounceEffect = Instantiate(smallExplosionEffect, contactPoint, Quaternion.identity);

        // Destroy the effect after 1 second
        Destroy(bounceEffect, 1f);
    }
    void Stop()
    {
        if (Timer < 1f)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            Timer += Time.deltaTime;
        }
    }
}
