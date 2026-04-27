using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Rigidbody2D rigidBody;
    public float speed = 6f;
    public Vector2 limits = new Vector2(-4.5f, 4.5f);

    private GameObject ball;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        ball = GameObject.Find("Ball");
    }

    void Update()
    {
        if(ball != null)
        {
            float targetY = Mathf.Clamp(ball.transform.position.y, limits.x, limits.y);
            Vector2 targetPosition = new Vector2(transform.position.x, targetY);
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, Time.deltaTime * speed);
        }
    }
}
