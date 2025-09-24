using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodController : MonoBehaviour
{
    public int scoreAdded;
    Vector3 rotateAmount= new Vector3(0f, 0f, 100);

    void Update()
    {
        transform.position += -Vector3.up * GameManager.gm.dropSpeed * Time.deltaTime;
        transform.Rotate(rotateAmount*Time.deltaTime);
        if(transform.position.y < GameManager.gm.bottomLine)
            Destroy(this.gameObject);
    }

    void OnTriggerEnter(Collider other){
        if(other.gameObject.CompareTag("Player")){
            GameManager.gm.CaughtFood(scoreAdded);
            Destroy(this.gameObject);
        }
    }
}
