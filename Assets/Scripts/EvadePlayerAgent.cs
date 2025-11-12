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
    [SerializeField]
    private float moveSpeed = 1f;
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.position);
        sensor.AddObservation(pursuerTransform.position);
    }
    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = actions.ContinuousActions[0];
        float moveY = actions.ContinuousActions[1];
        transform.position += new Vector3(moveX, moveY, 0) * moveSpeed * Time.deltaTime;
        
    }
}
