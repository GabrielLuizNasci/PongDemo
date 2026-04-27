using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    public GameManager gameManager;
    private Rigidbody2D rigidBody;
    [SerializeField] private float speed = 5f;
    public float speedUp = 1.1f;

    public void ResetBall()
    {
        transform.position = Vector2.zero;

        if(rigidBody == null)
        {
            rigidBody = GetComponent<Rigidbody2D>();
        }

        float speedX = Random.value > 0.5f ? 1f : -1f;
        float speedY = Random.value > 0.5f ? 1f : -1f;
        rigidBody.velocity = new Vector2(speed * speedX, speed * speedY);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 newVelocity = rigidBody.velocity;

            newVelocity.y = -newVelocity.y;
            rigidBody.velocity = newVelocity;
        }

        if(collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Player"))
        {
            rigidBody.velocity = new Vector2(-rigidBody.velocity.x, rigidBody.velocity.y);
            rigidBody.velocity *= speedUp;
        }

        if (collision.gameObject.CompareTag("EnemyWall"))
        {
            gameManager.setPlayerScore();
            ResetBall();
        } else if (collision.gameObject.CompareTag("PlayerWall"))
        {
            gameManager.setEnemyScore();
            ResetBall();
        }
    }
}
