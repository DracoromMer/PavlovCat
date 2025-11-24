using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class EvadePlayerAgentParaense : Agent
{
    [Header("Player Components")]
    [SerializeField] private Transform player;         
    [SerializeField] private SpriteRenderer visual;      
    [SerializeField] private GameController gameController;
    Animator animator;
    private Rigidbody2D rb;
    private Vector2 lastPlayerPos;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-3.5f, -3.5f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(3.5f, 3.5f);
    private bool isTouchingFence = false;

    

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        animator = GetComponentInChildren<Animator>();
       
    }

    public override void OnEpisodeBegin()
    {
        // Random spawn position
        float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
        transform.localPosition = new Vector2(randomX, randomY);
        animator.Play("Idle");
        
        // Reset collision 
        isTouchingFence = false;
    }

    public override void CollectObservations(VectorSensor sensor)
    {   
       

        // Vector that gets the distance between the player and the Cat
        Vector2 toPlayer = (Vector2)player.localPosition - (Vector2)transform.localPosition;
    

        //Giving the information for the AI to process
        sensor.AddObservation(toPlayer); 
        sensor.AddObservation(player.localPosition);
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(isTouchingFence);

      
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // Assining two numbers, one for the X axis, and other for the Y axis
        float moveX = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float moveY = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);

        //Creating a Vector2 to control the movement based on the variables above
        Vector2 moveDir = new Vector2(moveX, moveY);
       //Using the Vector to add velocity to the Rigidbody and controlling the speed with a float
        rb.velocity = moveDir * moveSpeed;
        animator.Play("Run");

        


        // Condicionals to flip the sprite based on the moveX component in the moving Vector
        if (moveX > 0.01f) 
        {
        visual.flipX = false;
        }
        else if (moveX < -0.01f) 
        {
        visual.flipX = true;
        }

        // A distance Vector that is base to give reward to the Ai
        float dist = Vector2.Distance(transform.localPosition, player.localPosition);

        // Reward based on the distance
        AddReward(0.002f * dist);

        // Subtracting reward per frame to make the Ai avoid standing still
        AddReward(-0.001f);
        if (isTouchingFence)
        {
            AddReward(-0.005f);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        // Heuristics Method for test in case is needed
        var cont = actionsOut.ContinuousActions;
        cont[0] = Input.GetAxis("Horizontal");
        cont[1] = Input.GetAxis("Vertical");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Giving a Negative reward in case the Cat collides with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            AddReward(-1.0f);
            gameController.PlayerTouchAgent();
            EndEpisode();
        }

        // Negative reward for colliding with the wall
        if (collision.gameObject.CompareTag("fence"))
        {
            isTouchingFence = true;
            AddReward(-0.1f);
        }

        
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Track when the agent exits the fence collision
        if (collision.gameObject.CompareTag("fence"))
        {
            isTouchingFence = false;
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        // A little bit bigger negative reward to avoid getting stuck in the corners of the arena
        if (collision.gameObject.CompareTag("ledge"))
        {
            AddReward(-0.3f);
        }
    }
}
