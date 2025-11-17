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
    [SerializeField]
    GameObject Learned;
    Animator animator;
    Rigidbody2D rb;
    [SerializeField]
    float moveSpeed = 3f;
    Vector3 distance = new Vector3();
    float lastDistance;

    public override void OnEpisodeBegin()
    {
        transform.position = new Vector3(-3.5f,0,0);
        Vector3 d = pursuerTransform.position - transform.position;
        lastDistance = Vector2.Distance(transform.position, pursuerTransform.position);
    }
     void Start() 
    {
        Learned.SetActive(false);
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 5f)
        {
            LearnedPopup();
            timer = 0f;
        }
    }
    public void LearnedPopup()
    { 
        Learned.SetActive(true);
        StartCoroutine(HideLearnedPopup());
    }
    IEnumerator HideLearnedPopup()
    {
        yield return new WaitForSeconds(2f);
        Learned.SetActive(false);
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
        
        Vector3 movement = new Vector2(moveX, moveY);
        Vector3 distance = (pursuerTransform.position - transform.position);
        
        GameObject pursuer = GameObject.FindGameObjectWithTag("Player");
        if (pursuer != null)
        {
            AddReward(0.1f * distance.magnitude);
        }
        
        

        // recompensa por AUMENTAR distância

        

       

        // pequena punição constante para evitar ficar parado
        AddReward(-0.001f);
        rb.velocity = movement * moveSpeed;
        //transform.position += movement * moveSpeed * Time.deltaTime;
        
        animator.Play("Run");
        
        //Vector2 direction = (pursuerTransform.position + transform.position).normalized;




        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AddReward(-10f);
            EndEpisode();
        }
        if (collision.gameObject.CompareTag("fence"))
        {
            //AddReward(-0.5f);
        }
        
    }
}
