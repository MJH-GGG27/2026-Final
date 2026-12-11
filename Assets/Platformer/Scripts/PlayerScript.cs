using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    //I like to make variables for all my components even
        //if I'm not sure if I'll use them in code
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll;
    public ParticleSystem PS;
    public AudioSource AS;
    
    //My personal stats
    public float Speed = 5;
    public float JumpPower = 3;
    public float Gravity = 1.5f;

    //This is how many points we currently have
    public int Score = 0;

    public ScoreManager scoreScript;

    // This is the player's health
    public int Health = 3;

    public TextMeshPro ScoreText;

    public TextMeshPro HealthText;


    //Variables I use to track my state
    public bool OnGround = false;
    public bool FacingLeft = false;
      //If this is over 0, I'm stunned and can't move
    public float Stunned = 0;
    
    //My Sound Effects
    public AudioClip JumpSFX;
    
    void Start()
    {
        //Set our rigidbody's gravity to match our stats 
        RB.gravityScale = Gravity;

        //During setup we call UpdateScore to make sure our score text looks correct
        UpdateScore();
        UpdateHealth();
    }

    void Update()
    {
        //If I'm stunned. . .
        if (Stunned > 0)
        {
            //Make my stun timer go down
            Stunned -= Time.deltaTime;
            //If I'm still stunned, change my appearance
            if(Stunned > 0)
                SR.color = Color.gray;
            else //But if enough time passed, make me not stunned-looking
                SR.color = Color.white;
            //Don't run any of the code below, because I'm stunned
            return;
        }
        
        //I'll use this variable to track the movement I want
        //By default, I move like I moved last frame
        Vector2 vel = RB.linearVelocity;

        if (Keyboard.current.rightArrowKey.isPressed)
        { 
            //If I hit right, move right
            vel.x = Speed;
            //If I hit right, mark that I'm not facing left
            FacingLeft = false;
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        { 
            //If I hit left, move right
            vel.x = -Speed;
            //If I hit left, mark that I'm facing left
            FacingLeft = true;
        }

        // variable that tracsks if player is touching ground
        // when jump, change variable to false
        // if variable is false, change gravity to half,
        // once player collision enters2D with the ground change variable to true
        // if variable is true, set gravity back to 1

        //If I hit up, float
        if (Keyboard.current.upArrowKey.isPressed)
        { 
            vel.y = JumpPower;
            //Emit 5 dust cloud particles
            PS.Emit(5);
            //Play my jump sound
            AS.PlayOneShot(JumpSFX);
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;
        //Use my FacingLeft variable to make my sprite face the right way
        SR.flipX = FacingLeft;

        //If I fall into the void...
        if (transform.position.y < -20)
        {
            //Give me a game over
            SceneManager.LoadScene("You Lose");
        }

    }


    private void OnCollisionEnter2D(Collision2D other)
    {  
        //If I collide with something solid, mark me as being on the ground
        OnGround = true;

        //If what I hit was an enemy. . .
        EnemyScript es = other.gameObject.GetComponent<EnemyScript>();
        if (es != null)
        {
            //Set me to be stunned
            Stunned = 0.5f;
            //Pick a direction to throw me in
            Vector2 vel = new Vector2(5, 5);
            //If the monster's to my right, throw me left
            if (other.transform.position.x > transform.position.x)
                vel.x *= -1;
            //And toss me
            RB.AddForce(vel,ForceMode2D.Impulse);
        }

        {
            //This checks to see if the thing you bumped into had the SpikeBall tag
            //If it does...
            if (other.gameObject.CompareTag("SpikeBall"))
            {
                UpdateHealth();

                Health--;
                if (Health <= 0)
                {
                    //Run your 'you lose' function!
                    Die();
                }

            }



            //This checks to see if the thing you bumped into has the GemScript script on it
            GemScript gem = other.gameObject.GetComponent<GemScript>();
            //If it does, run the code block belows
            if (gem != null)
            {
                //Tell the gem that you bumped into them so they can self destruct or whatever
                gem.GetBumped();
                //Make your score variable go up by one. . .
                Score++;
                //And then update the game's score text
                UpdateScore();

                if (Score >= 4)
                {
                    Win();
                }
            }
        }

}

    //This function updates the game's score text to show how many points you have
    //Even if your 'score' variable goes up, if you don't update the text the player doesn't know
    public void UpdateScore()
    {
        ScoreText.text = "Score: " + Score;
    }

    public void UpdateHealth()
    {
        HealthText.text = "Health: " + Health;
    }

    //If this function is called, the player character dies. The game goes to a 'Game Over' screen.
    public void Die()
    {
        SceneManager.LoadScene("Game Over");
    }

    public void Win()
    {
        SceneManager.LoadScene("You Win");
    }
}
