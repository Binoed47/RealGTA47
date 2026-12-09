using System.Collections.Generic;
using UnityEngine;

public class BouncingBall : MonoBehaviour
{
    [SerializeField] private float speedThreshold = 2f;
    [SerializeField] private float bounceSpeed = 8f;
    [SerializeField] private Color belowThresholdColor = Color.red;

    private Rigidbody rb;
    private Renderer ballRenderer;
    private Color defaultColor;

    private bool isBelowThreshold;
    private readonly List<float> lowSpeedIntervals = new List<float>();

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballRenderer = GetComponent<Renderer>();
        defaultColor = ballRenderer.material.color;
    }

    private void FixedUpdate()
    {
        Vector3 vel = rb.linearVelocity;
        vel.x = 0f;
        vel.z = 0f;
        rb.linearVelocity = vel;

        float currentSpeed = Mathf.Abs(rb.linearVelocity.y);

        if (currentSpeed < speedThreshold)
        {
            if (!isBelowThreshold)
            {
                isBelowThreshold = true;
                ballRenderer.material.color = belowThresholdColor;
            }

            lowSpeedIntervals.Add(Time.fixedDeltaTime);
        }
        else if (isBelowThreshold)
        {
            isBelowThreshold = false;
            ballRenderer.material.color = defaultColor;

            float totalTime = 0f;
            int index = 0;

            do
            {
                totalTime += lowSpeedIntervals[index];
                index++;
            } while (index < lowSpeedIntervals.Count);

            Debug.Log($"Time below speed threshold: {totalTime:F3} s");
            lowSpeedIntervals.Clear();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        rb.linearVelocity = new Vector3(0f, bounceSpeed, 0f);
    }
}
