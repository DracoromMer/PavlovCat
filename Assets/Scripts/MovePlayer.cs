using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents.SideChannels;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    [SerializeField] SpriteRenderer visual;
    Animator animator;
    [SerializeField]
    private float MOVEMENT_SPEED = 3f;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-3.5f, -3.5f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(3.5f, 3.5f);
    
    public GameController gameController;
    Rigidbody2D rb;
    float x;
    float y;

    void Start()
    {
        gameController = FindObjectOfType<GameController>();
        visual = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();   
        animator = GetComponentInChildren<Animator>();
    }
    void Update()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxis("Vertical");

        FlipSprite(x);
    }
    void FixedUpdate()
    {   
        Vector3 moveDir = new Vector3(x, y, 0).normalized;
        transform.localPosition += moveDir * Time.deltaTime * MOVEMENT_SPEED;
        if (x != 0 || y != 0)
        {
            animator.Play("Run");
        }
        else
        {
            animator.Play("Idle");
        }
        //rb.velocity = new Vector2(x, y) * MOVEMENT_SPEED;
    }

    private void FlipSprite(float _x)
    {
        if (_x > 0) visual.flipX = false;
        else if (_x < 0) visual.flipX = true;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cat"))
        {
            // random spawn position 
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            transform.localPosition = new Vector3(randomX, randomY, 0);
            
            // Reset movement inputs 
            x = 0;
            y = 0;
            //gameController.PlayerTouchAgent();
        }
    }
}
