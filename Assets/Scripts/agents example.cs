using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class EvadePlayerAgentExample : Agent
{
    [Header("References")]
    [SerializeField] private Transform player;           // Player transform
    [SerializeField] private SpriteRenderer visual;      // Cat sprite
    [SerializeField] private GameController gameController;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float arenaHalfSize = 5f;   // -5..5 on X & Y

    private Rigidbody2D rb;
    private Vector2 lastPlayerPos;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (visual == null)
        {
            visual = GetComponentInChildren<SpriteRenderer>();
        }

        if (gameController == null)
        {
            gameController = FindObjectOfType<GameController>();
        }

        if (player != null)
        {
            lastPlayerPos = player.localPosition;
        }
    }

    public override void OnEpisodeBegin()
    {
        // Reset agent position
        transform.localPosition = new Vector2(-3.5f, 0 );

        // Reset player position somewhere else in the arena
        if (player != null)
        {
            player.localPosition = new Vector2(3.5f, 0);

            lastPlayerPos = player.localPosition;
        }

        // Stop cat movement
        if (rb != null) rb.velocity = Vector2.zero;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        if (player == null)
        {
            // If something is wrong, still keep sensor sizes consistent
            sensor.AddObservation(Vector2.zero); // relative position
            sensor.AddObservation(Vector2.zero); // player velocity
            sensor.AddObservation(Vector2.zero); // agent velocity
            return;
        }

        // Relative position from cat to player
        Vector2 toPlayer = (Vector2)player.localPosition - (Vector2)transform.localPosition;

        // Approximate player velocity
        Vector2 playerVel = ((Vector2)player.localPosition - lastPlayerPos) / Time.deltaTime;
        lastPlayerPos = player.localPosition;
        // Agent velocity
        Vector2 agentVel = rb != null ? rb.velocity : Vector2.zero;

        // Normalize by arena size and moveSpeed to keep values ~[-1,1]
        sensor.AddObservation(toPlayer / arenaHalfSize);   // 2 floats
        sensor.AddObservation(playerVel / moveSpeed);      // 2 floats
        sensor.AddObservation(agentVel / moveSpeed);       // 2 floats
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // Continuous actions: [-1,1] for X and Y
        float moveX = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float moveY = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
        Vector2 moveDir = new Vector2(moveX, moveY);

        if (rb != null)
        {
            rb.velocity = moveDir * moveSpeed;
        }
        else
        {
            transform.localPosition += (Vector3)(moveDir * moveSpeed * Time.deltaTime);
        }

        // Flip sprite
        if (visual != null)
        {
            if (moveX > 0.01f) visual.flipX = false;
            else if (moveX < -0.01f) visual.flipX = true;
        }

        // Reward for staying FAR from the player
        if (player != null)
        {
            float dist = Vector2.Distance(transform.localPosition, player.localPosition);
            float distNorm = Mathf.Clamp01(dist / arenaHalfSize); // 0..1

            // Small positive reward each step for distance
            AddReward(0.002f * distNorm);
        }

        // Small time penalty so it does not learn to just stand still forever
        AddReward(-0.001f);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        // Keyboard control for testing
        var cont = actionsOut.ContinuousActions;
        cont[0] = Input.GetAxis("Horizontal");
        cont[1] = Input.GetAxis("Vertical");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If the player catches the cat, big negative reward and end the episode
        if (collision.gameObject.CompareTag("Player"))
        {
            AddReward(-1.0f);

            if (gameController != null)
            {
                gameController.PlayerTouchAgent();
            }

            EndEpisode();
        }

        // Optional: light penalty to avoid walls
        if (collision.gameObject.CompareTag("fence"))
        {
            AddReward(-0.1f);
        }
    }
}
