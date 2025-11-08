using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{
    //declares ballPrefab variable to used
    public GameObject ballPrefab;
    //declares speed of tank
    public float speed;
    //declares reference of system manager class
    public SystemManager systemManager;


    // Start is called before the first frame update
    void Start()
    {
        //sets default speed to 2 of tank
        speed = 2F;
        //creates new system manager object
        systemManager = new SystemManager();

    }

    // Update is called once per frame
    void Update()
    {
        //moves unless wave is equal to 0, which is only possible if tank runs out of lives
        if (!(systemManager.getWave() == 0))
        {
            //tank moves upon pressing the w and s keys
            transform.Translate(0, Time.deltaTime * Input.GetAxis("Vertical") * speed, 0);
            //tank rotates upon pressing a and d keys
            transform.Rotate(0, 0, Time.deltaTime * Input.GetAxis("Horizontal") * 50.0f);

            //shoots a ball upon pressing space key
            if (Input.GetKeyDown("space"))
            {
                //calls shoot ball method
                shootBall();
            }
        }
    }
    public void shootBall()
    {
        //instantiates a new ball assigned to newBall
        GameObject newBall = (GameObject)Instantiate(ballPrefab, transform.position, GameObject.Find("Gun").transform.rotation);

        //destroys ball automatically after 3 seconds from being fired
        StartCoroutine(destroyBall(3.0F, newBall));

    }
    //function called to destroy ball
    IEnumerator destroyBall(float delay, GameObject target)
    {
        //wait for seconds (3 in this case)
        yield return new WaitForSeconds(delay);

        //destroys ball
        Destroy(target);
    }
}
