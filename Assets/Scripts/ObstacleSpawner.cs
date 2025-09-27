using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstacle_prefab;
    public Vector2 spawn_time = new Vector2(3f, 6f);
    public Transform spawn_point;

    public float base_speed = -1f;
    public float speed_increment = -1f;
    public float max_speed = -20f;

    private float timer;
    private float next_spawn_time;
    private float current_speed;

    private int last_input_count = 0;
    private List<Rigidbody2D> obstacles = new List<Rigidbody2D>();

    public Walker counter;

    void Start()
    {
        current_speed = base_speed;
    }

    void Update()
    {
        // --- Spawning on timer ---
        timer += Time.deltaTime;
        if (timer >= next_spawn_time)
        {
            SpawnObstacle();
            timer = 0f;
            SetNextSpawnTime();
        }

        // --- Check if new key presses happened ---
        if (counter != null && counter.steps > last_input_count)
        {
            int new_presses = counter.steps - last_input_count;
            last_input_count = counter.steps;

            // Increase global speed
            current_speed += speed_increment * new_presses;
            current_speed = Mathf.Max(current_speed, max_speed); // clamp to max

            // Update all obstacles to match new speed
            foreach (var rb in obstacles)
            {
                if (rb != null)
                    rb.linearVelocity = new Vector2(current_speed, 0f);
            }
        }
    }

    private void SpawnObstacle()
    {
        GameObject obj = Instantiate(obstacle_prefab, spawn_point.position, Quaternion.identity);
        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(current_speed, 0f);
            obstacles.Add(rb);
        }
    }

    private void SetNextSpawnTime()
    {
        next_spawn_time = UnityEngine.Random.Range(spawn_time.x, spawn_time.y);
    }

    public void ResetSpeed(float reset_value = -1f)
    {
        current_speed = reset_value;
        foreach (var rb in obstacles)
        {
            if (rb != null)
                rb.linearVelocity = new Vector2(current_speed, 0f);
        }
    }

    public void TriggerSpeedBoost()
    {
        Boost(-30f, 10f);
    }

    public void Boost(float new_max_speed, float duration = 10f)
    {
        StartCoroutine(BoostRoutine(new_max_speed, duration));
    }

    private IEnumerator BoostRoutine(float new_max_speed, float duration)
    {
        float old_max_speed = max_speed;
        float old_current_speed = current_speed;

        max_speed = new_max_speed;
        current_speed = max_speed;

        foreach (var rb in obstacles)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(current_speed, 0f);
            }
        }

        yield return new WaitForSeconds(duration);

        max_speed = old_max_speed;
        current_speed = old_current_speed;

        foreach (var rb in obstacles)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(current_speed, 0f);
            }
        }
    }
}

