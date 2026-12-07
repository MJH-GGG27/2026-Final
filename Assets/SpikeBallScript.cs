using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SpikeBallScript : MonoBehaviour
{
    public Rigidbody2D RB;
    public Collider2D Coll; //My main collider

    public float Speed = 2;
    public float Gravity = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }


}
