using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoUp : MonoBehaviour
{
    public Rigidbody2D body;
    public int force = 10;
    public GameManager manager;
    private bool birdAlive = true;
    public JoSpawner spawner;
    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("manager").GetComponent<GameManager>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)==true && birdAlive==true)
        {
           body.velocity= Vector2.up*force;
        }
        if (transform.position.y < -6 || transform.position.y>6)
        {
            over();
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        over();
    }
    void over()
    {
        manager.gameOver();
        birdAlive = false;
        spawner.stopSpawner();
    }
}
