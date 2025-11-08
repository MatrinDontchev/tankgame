using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    GameObject gunObject;
    //public Quaternion gunRotation = gunObject.transform.rotation;
    // Start is called before the first frame update
    void Start()
    {
        
    }
   
  

    // Update is called once per frame
    void Update()
    {
        //Get the position of cursor
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        //Get the difference in mouse position and position of gun
        Vector3 direction = mousePos - transform.position;

        //Get the angle between the gun and cursor
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        //Changes the rotation of gun
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);





    }
}
