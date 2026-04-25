using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    [SerializeField]  float speed = 5f;
    
    void Start()
    {
            ınstractions();

    }

    void Update()
    {
       mover();
       
    }

    void mover()
    {
        float xValue = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float yValue = 0f;
        float zValue = Input.GetAxis("Vertical") * speed * Time.deltaTime;

        transform.Translate(xValue, yValue, zValue);
    }
    void ınstractions()
    {
        Debug.Log("Use WASD or Arrow keys to move the player.");
    }
    
}
