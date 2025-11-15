using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class EvadePlayerAgentExample : Agent
{
    [SerializeField]
    private Transform pursuerTransform;   // player
    [SerializeField]
    private float moveSpeed = 3f;

    float timer = 0f;
    float previousDistance;

    public override void OnEpisodeBegin()
    {
        // Reset timer
        timer = 0f;

        // Randomize positions of cat and player inside some area
        // (tweak the ranges to match your scene)
        transform.position = new Vector3(Random.Range(-4f, 4f), Random.Range(-3f, 3f), 0f);
        pursuerTransform.position = new Vector3(Random.Range(-4f, 4f), Random.Range(-3f, 3f), 0f);

        // Store initial distance
        previousDistance = Vector3.Distance(transform.position, pursuerTransform.position);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Relative position is more useful than raw world positions
        Vector3 toPursuer = pursuerTransform.position - transform.position;

        sensor.AddObservation(transform.position); // optional
        sensor.AddObservation(toPursuer);          // where the player is relative to the cat
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // 2 continuous actions: X and Y movement, each in [-1, 1]
        float moveX = actions.ContinuousActions[0];
        float moveY = actions.ContinuousActions[1];

        Vector2 move = new Vector2(moveX, moveY);
        if (move.magnitude > 1f) move = move.normalized; // avoid faster diagonal speed

        transform.position += (Vector3)(move * moveSpeed * Time.deltaTime);

        // ---- Reward shaping: run AWAY from the player ----
        float currentDistance = Vector3.Distance(transform.position, pursuerTransform.position);
        float distanceDelta = currentDistance - previousDistance;

        // If distance increased -> positive reward, if decreased -> negative
        AddReward(0.01f * distanceDelta);

        // Small time penalty so it doesn’t just stand still
        AddReward(-0.0005f);

        previousDistance = currentDistance;

        // Episode timeout (survive for 5 seconds)
        timer += Time.deltaTime;
        if (timer >= 5f)
        {
            // Bonus for surviving
            AddReward(0.5f);
            EndEpisode();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Got caught = big penalty
            SetReward(-1f);
            EndEpisode();
        }
    }
}
