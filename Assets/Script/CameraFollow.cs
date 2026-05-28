using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 10f;

    public Vector2 minBound;
    public Vector2 maxBound;

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPos = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        Vector3 smoothedPos = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );

        smoothedPos.x = Mathf.Clamp(smoothedPos.x, minBound.x, maxBound.x);
        smoothedPos.y = Mathf.Clamp(smoothedPos.y, minBound.y, maxBound.y);

        transform.position = smoothedPos;
    }
}

