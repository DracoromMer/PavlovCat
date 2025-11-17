using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    [SerializeField] SpriteRenderer visual;
    [SerializeField]
    private float MOVEMENT_SPEED = 3f;
    public GameController gameController;
    float x;
    float y;

    void Start()
    {
        gameController = FindObjectOfType<GameController>();
        visual = GetComponentInChildren<SpriteRenderer>();
    }
    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        FlipSprite(x);
    }
    void FixedUpdate()
    {   
        transform.localPosition += new Vector3(x, y) * Time.deltaTime * MOVEMENT_SPEED;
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
            transform.localPosition = new Vector3(3.5f, 0, 0);
            //gameController.PlayerTouchAgent();
        }
    }
}
