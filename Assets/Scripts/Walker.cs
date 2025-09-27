using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using TMPro;

public class Walker : MonoBehaviour
{
    Rigidbody2D rb;
    public int steps;
    public int last_steps;
    public int points;
    public TextMeshProUGUI step_text;
    public TextMeshProUGUI point_text;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        steps = 1000;
        points = 0;
        step_text.text = "Distance: " + steps + "km";
        point_text.text = "Points: " + points;
    }

    void Update()
    {
        // check if steps increased since last frame
        if (steps != last_steps)
        {
            // check difference
            int difference = steps - last_steps;
            // 1 point per 20 steps
            for (int i = 0; i < difference; i++)
            {
                if ((last_steps + i + 1) % 20 == 0)
                {
                    points++;
                    UpdatePoints();
                }
            }
            last_steps = steps;
            UpdateSteps();
        }
    }

    public void SpendPoints(int amount)
    {
        if (points - amount >= 0)
        {
            points -= amount;
            UpdatePoints();
        }
        else
        {
            Debug.Log("Not enough points");
        }
    }
    
    public void UpdateSteps()
    {
        if (step_text != null)
            step_text.text = $"Distance: {steps} km";
    }

    public void UpdatePoints()
    {
        if (point_text != null)
            point_text.text = $"Points: {points}";
    }
}
