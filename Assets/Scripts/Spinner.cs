using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float yAngle = 2f;
    [SerializeField] float xAngle = 0f;
    [SerializeField] float zAngle = 0f;
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(xAngle, yAngle, zAngle);
    }
}
