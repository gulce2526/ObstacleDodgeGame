using UnityEngine;

public class Triggering : MonoBehaviour
    
{
    [SerializeField] GameObject bullet;
    [SerializeField] GameObject bullet1;
    [SerializeField] GameObject bullet2;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            bullet1.SetActive(true);
            bullet1.SetActive(true);
            bullet2.SetActive(true); 

        }
    }
 
}
