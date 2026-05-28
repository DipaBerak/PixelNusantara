using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2.5f;
    public float minX;
    public float maxX;

    private int direction = 1;

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        if (transform.position.x <= minX)
            direction = 1;
        else if (transform.position.x >= maxX)
            direction = -1;
    }
}


