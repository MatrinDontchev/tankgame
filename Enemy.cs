using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int health;
    private int strength;
    private float speed;

    public static int lives = 5;
    public static int enemiesLeft;

    float posX;
    float posY;

    public GameObject tank;

    //float angle = (tank.transform.Position.x - transform.Position.x)/(tank.transform.Position.y - transform.Position.y);

    //public Transform target = tank.transform;

    void Start()
    {  
        //increments enemies left upon creation of enemy
        enemiesLeft++;
        
        //by default sets enemy health to 1
        health = 1;

        //assign tank object or player to tank variable
        tank = GameObject.Find("Tank");

        //creates a switch statements that detects the type of enemy and assigns characteristics accordingly
       switch(gameObject.name)
       {
            //takes the name of the enemy spawned
            case "Normal(Clone)":
                //health of enemy (how many shots it takes to kill it)
                health = 2;
                //strength of enemy (how many lives it takes from player)
                strength = 1;
                //speed of enemy (how fast it moves)
                speed = 1.5F;
                //break statement to end the case
                break;
            //the characteristics apply to the rest of the enemies
            case "Tanky(Clone)":
                health = 7;
                strength = 2;
                speed = 1;
                break;
            case "Swift(Clone)":
                health = 1;
                strength = 1;
                speed = 2.5F;
                break;
            case "Big Tanky(Clone)":
                health = 25;
                strength = 3;
                speed = 0.7F;
                break;
            case "Big Swift(Clone)":
                health = 4;
                strength = 1;
                speed = 2.2F;
                break;
            case "Ghost(Clone)":
                health = 1;
                strength = 1;
                speed = 5F;
                break;
            case "Ironclad(Clone)":
                health = 50;
                strength = 5;
                speed = 1F;
                break;
            case "The Boss(Clone)":
                health = 250;
                strength = 5;
                speed = 1F;
                break;
        }
    }

    //detects if enemy collides with certain things
    private void OnCollisionEnter2D(Collision2D obj)
    {   
        //if the enemy touches the ball
        if (obj.gameObject.tag.Equals("Ball"))
        {
            //destroys ball if it got hit by the ball or bullet shot from the tank
            Destroy(obj.gameObject);
            //decreases health of enemy by 1
            health--;
        }
        //if the enemy touches the tank
        if (obj.gameObject.tag.Equals("Player"))
        {
            //decreases the lives by the strength of enemy that hit the player
            lives -= strength;
            //sets the health of enemy to 0, essentially killing it
            health = 0;
        }
    }
  
    // Update is called once per frame
    void Update()
    {

        //difference in x and y position of enemy and tank
        posX = tank.transform.position.x - transform.position.x;
        posY = tank.transform.position.y - transform.position.y;

        //sets the rotation of the enemy to be constantly equal to its default state
        transform.rotation = Quaternion.Euler(0, 0, 0);

        //follows the tank
        transform.Translate(Mathf.Cos(Mathf.Atan2(posY, posX)) * Time.deltaTime * speed, Mathf.Sin(Mathf.Atan2(posY, posX)) * Time.deltaTime * speed, 0);

        //if enemy loses all of its health
        if (health <= 0)
        {
            //decreases enemies left by 1
            enemiesLeft--;
            //destroys the enemy instance
            Destroy(gameObject);
        }
    }
    //returns the lives variable to be accessed by outside classes
    public int getLives()
    {
        return lives;
    }
    
    //returns the enemiesLeft variable to be accessed by outside classes
    public int getEnemiesLeft()
    {
        return enemiesLeft;
    }

    //changes the enemies left; used by the system manager briefly so that the coroutine function works properly and doesn't skip waves

    public void changeEnemiesLeft(bool isNegative)
    {
        //if statement takes bool argument
        if (isNegative)
            //decrements by 1
            enemiesLeft--;
        else
            //increments by 1
            enemiesLeft++;
    }
    
}
