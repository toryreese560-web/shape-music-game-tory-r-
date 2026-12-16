using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
 
    public float health = 100f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "enemy"){
            health -= 10;
            if (health<=0){
                Destroy(gameObject);
            }            
        }
        Debug.Log("OnCollisionEnter2D");
    }

}
