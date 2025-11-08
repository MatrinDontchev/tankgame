using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    //declares variable for speed
    private float speed;

    void Start()
    {
        //initial speed of ball
        speed = 5.0F;

        //makes sure gun appears right at the end of the barrel
        transform.Translate(0, 1.2F, 0);

        //matches rotation so speed direction aligns with direction of gun
        transform.rotation = GameObject.Find("Gun").transform.rotation;
    }
    void Update()
    {   
        //moves ball upon instantiation
        transform.Translate(0, speed * Time.deltaTime, 0);
    }
}
