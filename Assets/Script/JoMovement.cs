using UnityEngine;

public class JoMovement : MonoBehaviour
{
    public float speed=2;
    public float Dead = -23;
    void Update()
    {
        transform.position = transform.position+(Vector3.left*speed*Time.deltaTime);

        if(transform.position.x < Dead)
        {
           Destroy(gameObject);
        }
    }
   
}
