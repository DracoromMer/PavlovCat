using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class EvadePlayerAgent : Agent
{       
    [SerializeField]
    private Transform pursuerTransform;
    float timer = 0f;
    public override void OnEpisodeBegin()
    {
        transform.position = new Vector3(-3.5f,0,0);
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 5f)
        {
            SetReward(1f);
            EndEpisode();
            timer = 0f;
        }
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.position);
        sensor.AddObservation(pursuerTransform.position);
        Debug.Log("Observation recorded");
    }
    public override void OnActionReceived(ActionBuffers actions)
    {
        Debug.Log(actions.ContinuousActions[0]);
        float moveX = actions.ContinuousActions[0];
        float moveY = actions.ContinuousActions[1];
        float moveSpeed = 1f;
        transform.position += new Vector3(moveX, moveY, 0) * moveSpeed * Time.deltaTime;
        //Vector2 direction = (pursuerTransform.position + transform.position).normalized;

        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SetReward(-1f);
            EndEpisode();
        }
    }
}
