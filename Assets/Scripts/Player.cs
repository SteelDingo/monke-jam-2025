using System;
using Mono.Cecil.Cil;
using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    private KeyCode expected_key = KeyCode.A;
    public Walker walker;
    public Obstacle obstacle;
    bool on_floor;
    float upward_force = 50000f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // alternate expected keys to be pressed
    void Update()
    {
        if (Input.GetKeyDown(expected_key))
        {
            Debug.Log($"{expected_key} was pressed");
            // increase steps
            walker.steps++;

            // TODO move "player" forward (move obstacles)
            //obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

            //obstacle.rb.AddForce(new Vector2(-obstacle.movement_speed, 0));

            // switch prompt to d
            expected_key = (expected_key == KeyCode.A) ? KeyCode.D : KeyCode.A;
        }
        else if (!Input.GetKeyDown(expected_key))
        {
            //Debug.Log("wrong key");
            // TODO stop player/slow momentum
        }

        if (Input.GetKeyDown(KeyCode.Space) && on_floor)
        {
            rb.AddForce(new Vector2(0, upward_force), ForceMode2D.Impulse);
        }
    }

    // is player on the floor
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // check if object is floor
        if (collision.gameObject.CompareTag("Floor"))
        {
            on_floor = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // if not on floor
        if (collision.gameObject.CompareTag("Floor"))
        {
            on_floor = false;
        }
    }
}
