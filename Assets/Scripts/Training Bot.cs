using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingBot : MonoBehaviour
{
    [SerializeField]
    Transform agent;
    [SerializeField]
    float speed = 3f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void FixedUpdate()
    {
         Vector3 direction = (agent.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }
}
