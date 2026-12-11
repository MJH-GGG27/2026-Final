
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyScript : MonoBehaviour
{
    //My Components
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll; //My main collider
    
    //My personal stats
    public float Speed = 2;
    public float Gravity = 3;
    
    //Variables I use to track my state
    public bool OnGround = false;
    public bool FacingLeft = false;
    
    void Start()
    {
        //When I come into existence, let the GM know
        GameManager.Me.AllEnemies.Add(this);
    }

    void Update()
    {
        //I'll use this variable to track the movement I want
        //By default, I move like I moved last frame
        Vector2 vel = RB.linearVelocity;

        //If I'm facing right, move right. . .
        if (!FacingLeft)
        { 
            vel.x = Speed;
        }
        else //Otherwise, move left
        { 
            vel.x = -Speed;
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;

        //If I fall off the bottom of the screen, self destruct
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }

        Vector3 where = new Vector3();
        where.x = Random.Range(-10.05f, 10.05f);
        
    }


    private void OnDestroy()
    {
        //When I die, remove me from the list of enemies on the GM
        GameManager.Me.AllEnemies.Remove(this);
    }
}
