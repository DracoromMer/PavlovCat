using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JogadordoRemo : MonoBehaviour
{
   
    [Header("Target (ML Agent to chase)")]
    [SerializeField] private Transform agentTarget; // EvadePlayerAgentParaense transform

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float arenaHalfSize = 5f;

    private Rigidbody2D rb;
    private Vector2 moveDir;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (agentTarget == null)
        {
            moveDir = Vector2.zero;
            return;
        }

        // Direction from player to agent (chase the ML agent)
        Vector2 toAgent = (Vector2)agentTarget.position - rb.position;

        if (toAgent.sqrMagnitude > 0.0001f)
        {
            moveDir = toAgent.normalized;
        }
        else
        {
            moveDir = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = moveDir * moveSpeed;
    }

    private void LateUpdate()
    {
        // Keep the player inside the same arena limits as the agent
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -arenaHalfSize, arenaHalfSize);
        pos.y = Mathf.Clamp(pos.y, -arenaHalfSize, arenaHalfSize);
        transform.position = pos;
    }
}
