using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>(); // pega o script de vida do Player
    }

    private void OnCollisionEnter2D(Collision2D collision) // se usar 2D
    {
        if (collision.gameObject.CompareTag("Enemy")) // objeto específico com tag "Enemy"
        {
            health.TakeDamage(1); // perde 2 de vida
        }
    }
}

