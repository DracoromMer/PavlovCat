using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    [SerializeField] SpriteRenderer visual;
    public float MOVEMENT_SPEED = 5f;
    public Vector2 currentDirection;
    public Vector2 currentVelocity;
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        FlipSprite(x);

        Vector3 movementDirection = new Vector3(x, y);

        currentDirection = movementDirection;

        currentVelocity = movementDirection * MOVEMENT_SPEED;

        transform.position += movementDirection * Time.deltaTime * MOVEMENT_SPEED;
    }

    private void FlipSprite(float _x)
    {
        if (_x > 0) visual.flipX = false;
        else if (_x < 0) visual.flipX = true;
    }

    private void OnCollisionEnter2D(Collision2D collision){
    if (collision.gameObject.CompareTag("Cat"))
            {
            collision.gameObject.GetComponent<ContaVidas>().Pegou();
            collision.gameObject.GetComponent<CatBrainCEO>().Pegou2();
            Debug.Log("Funcionou");
            transform.position = new Vector3(4, 0, 0);
        }
    }
}
