using UnityEngine;

public class FlyAt : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float speed = 0.1f;
    void Awake()
    {
        gameObject.SetActive(false);
    }
    void Update()
    {
        
        MoveToPlayer();
        DestroyMissle();
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, Time.deltaTime * speed);
    }

    void DestroyMissle()
    {
        if (transform.position == player.position)
        {
            Destroy(gameObject);
        }
    }
}