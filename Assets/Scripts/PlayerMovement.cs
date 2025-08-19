using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 0.5f;
    private Rigidbody2D rb;
    private Vector2 input;
    private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>(); // pega o SpriteRenderer do player
    }

    // Update is called once per frame - used for inputs and timers
    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        input.Normalize(); // garante que diagonal não seja mais rápida

        // Flip do sprite
        if (input.x > 0)
        {
            spriteRenderer.flipX = false; // olhando pra direita
        }
        else if (input.x < 0)
        {
            spriteRenderer.flipX = true; // olhando pra esquerda
        }
    }

    // Called once per Physics frame - used for physics
    private void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log("colidiu");
    }
}