using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody player;
    float speed = 6;
    float xMin = -3.5f;
    float xMax = 3.5f;

    void Start()
    {
        player = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");

        player.velocity = new Vector3(x, -0.0f, 0.0f)*speed;

        transform.position = new Vector3(Mathf.Clamp(transform.position.x, xMin, xMax), transform.position.y, 0);
    }
}