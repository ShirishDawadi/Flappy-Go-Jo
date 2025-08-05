using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class ScoreIncrease : MonoBehaviour
{
    public GameManager manager;
    public AudioSource aud;
    public AudioClip clip;

    void Start()
    {
        manager= GameObject.FindGameObjectWithTag("manager").GetComponent<GameManager>();
    }
    
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer==3)
        {
            manager.updateScore(1);
            aud.PlayOneShot(clip);
        }
    }
}
