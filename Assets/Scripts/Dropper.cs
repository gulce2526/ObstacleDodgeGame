using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float dropTime = 3f;
    void Start()
    {

    }

    void Update()
    {
        if (Time.time >= dropTime)
        {
            Debug.Log("Drop!");
        }
    }
}
