using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class OverwauledAgent : Agent
{   
    [SerializeField]
    GameObject player;
    [SerializeField]
    GameObject LearnedPopup;

    float speed = 3f;

    float lastDistance;



    public override void CollectObservations(VectorSensor sensor)
    {   
        Vector2 positAgent = transform.position; 
        Vector2 positPlayer = player.transform.position;
        Vector2 distance = (positPlayer - positAgent);

        sensor.AddObservation(positAgent);
        sensor.AddObservation(positPlayer);
        //direção
        sensor.AddObservation(distance.normalized);
        sensor.AddObservation(distance.magnitude);
    }

    public override void OnEpisodeBegin()
    {
        lastDistance = Vector2.Distance(transform.position, player.transform.position);
        LearnedPopup.SetActive(false);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = actions.ContinuousActions[0];
        float moveY = actions.ContinuousActions[1];
        Vector3 movement = new Vector3(moveX, moveY, 0);
        transform.position += movement * speed * Time.deltaTime;

        float currentDistance = Vector2.Distance(transform.position, player.transform.position);
        if (currentDistance > lastDistance)
        {
            AddReward(0.1f);
        }
        else
        {
            AddReward(-0.1f);
        }
        if (currentDistance > 0.5f)
        {
            AddReward(1.0f);
            LearnedPopup.SetActive(true);
            EndEpisode();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            AddReward(-1.0f);
            EndEpisode();
        }
        if(collision.gameObject.CompareTag("fence"))
        {
            AddReward(-0.1f);
        }
    }
}
