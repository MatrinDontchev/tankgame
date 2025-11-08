using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SystemManager : MonoBehaviour
{
    //declares tank and wave variables
    public GameObject tank;
    public static int wave;

    //declares game object for each enemy
    public GameObject Swift;
    public GameObject Normal;
    public GameObject Tanky;
    public GameObject BigSwift;
    public GameObject BigTanky;
    public GameObject IronClad;
    public GameObject Ghost;
    public GameObject Boss;

    //declares variable for ui text for lives, game over, enemies left, and waves, respectively
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI enemiesLeftText;
    public TextMeshProUGUI waveText;

    public Enemy enemy;

    // Start is called before the first frame update
    void Start()
    {
        // initializes tank variable
        tank = GameObject.FindWithTag("Player");

        //initially makes game over text empty
        gameOverText.text = "";

        //makes new reference of enemy class
        enemy = new Enemy();

        //sets the wave to 0
        wave = 8;



    }
    void spawn()
    {
        //sets varying horde sizes so that random amounts of enemies are spawned
        int tiny = Random.Range(3, 6);
        int small = Random.Range(6, 10);
        int medium = Random.Range(10, 15);
        int large = Random.Range(15, 21);
        int huge = Random.Range(21, 30);

        //makes condition for each wave and ensures that the player is alive
        if (wave != 0 && enemy.getLives() > 0)
        {
            //each wave calls the enemySpawn() method with different game objects and horde sizes
            if (wave == 1)
            {
                enemySpawn(Normal, tiny);
            }
            if (wave == 2)
            {
                enemySpawn(Normal, small);
            }
            if (wave == 3)
            {
                enemySpawn(Normal, small);
                enemySpawn(Tanky, tiny);
            }
            if (wave == 4)
            {
                enemySpawn(Normal, medium);
                enemySpawn(Tanky, small);
            }
            if (wave == 5)
            {
                enemySpawn(Normal, medium);
                enemySpawn(Tanky, small);
                enemySpawn(Swift, tiny);
            }
            if (wave == 6)
            {
                enemySpawn(Normal, large);
                enemySpawn(Tanky, small);
                enemySpawn(Swift, small);
            }
            if (wave == 7)
            {
                enemySpawn(Tanky, medium);
                enemySpawn(Swift, medium);
            }
            if (wave == 8)
            {
                enemySpawn(Tanky, medium);
                enemySpawn(Swift, medium);
                enemySpawn(BigTanky, small);
            }
            if (wave == 9)
            {
                enemySpawn(BigTanky, medium);
                enemySpawn(BigSwift, small);
                enemySpawn(Normal, huge);

            }
            if (wave == 10)
            {
                enemySpawn(BigTanky, medium);
                enemySpawn(BigSwift, medium);
                enemySpawn(Ghost, tiny);
            }
            if (wave == 11)
            {
                enemySpawn(BigTanky, medium);
                enemySpawn(BigSwift, medium);
                enemySpawn(Ghost, tiny);
                enemySpawn(IronClad, tiny);
            }
            if (wave == 12)
            {
                enemySpawn(Boss, 1);
                enemySpawn(IronClad, small);
            }
        }
    }

    //creates a spawn loocation for an enemy

    Vector3 newSpawnLocation()
    {
        //sets the width and height of enemy spawn location
        int width = 16;
        int height = 11;

        //ensures there is a 50/50 chance width and height are negative each so that there is a 25% chance an enemy spawns in each side 
        if (Random.Range(1, 3) == 2)
            width *= -1;
        if (Random.Range(1, 3) == 2)
            height *= -1;



        //creates that random location vector
        if (Random.Range(1, 3) == 2)
            return new Vector3(width, Random.Range(-height, height));
        return new Vector3(Random.Range(-width, width), height);
    }

    // Update is called once per frame
    void Update()
    {
        //ends the game when lives is less than or equal to 0
        if (enemy.getLives() <= 0 || wave == 13)
        {
            gameOverText.text = "You win!";
            wave = 0;
        }

        //calls waitForNextWave() function when there are no enemies, and increments enemies so that the function works
        if (enemy.getEnemiesLeft() == 0)
        {
            enemy.changeEnemiesLeft(true);
            StartCoroutine(WaitForNextWave());
            enemy.changeEnemiesLeft(false);
        }

        //sets the text to the lives of the player by calling the getLives() function from enemy
        livesText.text = "Lives: " + enemy.getLives();

        //sets the text to the enemies player by calling the getEnemiesLeft() function from enemy
        enemiesLeftText.text = "Enemies left: " + enemy.getEnemiesLeft();

        //sets the text to the wave
        waveText.text = "Wave " + wave;

        //ends the game if player runs out of lives
        if (enemy.getLives() <= 0)
        {
            //gameOver = true;
            gameOverText.text = "Game Over!";
        }
    }
    IEnumerator WaitForNextWave()
    {
        //makes sure there are no enemies left
        yield return new WaitUntil(() => enemy.getEnemiesLeft() == 0);

        //increments wave if the player is alive
        if (enemy.getLives() > 0)
            wave++;

        //calls the spawn function
        spawn();

        //makes sure there are no enemies left after enemies spawn again
        yield return new WaitUntil(() => enemy.getEnemiesLeft() == 0);
    }

    //takes parameters type of enemy and amount of enemies
    public void enemySpawn(GameObject type, int num)
    {
        //this loop spawns "type" enemy "num" times
        for (int i = 0; i < num; i++)
        {
            //instantiates or creates an enemy, taking in 3 parameters: type of enemy, its spawn location, and its rotation
            Instantiate(type, newSpawnLocation(), Quaternion.identity);
        }
    }

    //function that can be called from outside classes to get the wave
    public int getWave()
    {
        //returns the wave variable
        return wave;
    }
}

