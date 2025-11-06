using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Gem")
        {
            Destroy(collision.gameObject);  
            gameManager.AddScore(10);
           
        }
        else if (collision.gameObject.tag == "Cherry")
        {
            Destroy(collision.gameObject);
            gameManager.AddScore(5);
            
        }else if(collision.gameObject.tag == "Trap")
        {
            gameManager.GameOver();
            
        }
    }
}
