using Unity.VisualScripting;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    Rigidbody2D rb;
    public ObstacleSpawner spawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawner = GameObject.FindWithTag("Respawn").GetComponent<ObstacleSpawner>();
    }

    // Update is called once per frame
    void Update()
    {
        //rb.position += new Vector2(-movement_speed * Time.deltaTime, 0);
    }
    private void OnBecameInvisible()
    {
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            spawner.ResetSpeed(-1f);
            Destroy(this.gameObject);
        }
    }
}
