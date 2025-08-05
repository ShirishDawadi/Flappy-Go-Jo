using UnityEngine;

public class JoSpawner : MonoBehaviour
{ 
    public GameObject Jo;
    public float SpawnRate = 2;
    private float timer = 0;
    public float heightoffset = 10;
    private bool isDead=false;
    void Start()
    {
        joSpawn();
    }
    void Update()
    {
        if (timer < SpawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            
                joSpawn();
                timer = 0;
            
        }
    }
    void joSpawn()
    {
        if (isDead == false)
        {
            float lowPoint = transform.position.y - heightoffset;
            float highPoint = transform.position.y + heightoffset;
            Vector3 v3 = new Vector3(transform.position.x, Random.Range(lowPoint, highPoint), 0);
            Instantiate(Jo, v3, transform.rotation);
        }
        
    }
    public void stopSpawner()
    {
        isDead = true;
    }
}
