using UnityEngine;

public class Player : MonoBehaviour
{
    public float Speed;

    void Start()
    { 
        
      
    }
    void Update()
    {
        MovementPlayer();
    }
    public void MovementPlayer()
    {
        Debug.Log("Player try to move");

        /*float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");*/
        float x = Input.GetAxisRaw("Horizontal");//-> 0
        float y = Input.GetAxisRaw("Vertical");//-> 0

        Vector3 dir = new Vector3(x, y, 0);//-> vecctor.zero
        dir.Normalize();

        if(dir != Vector3.zero)
            transform.position += dir * Speed * Time.deltaTime;
    }

        
}
