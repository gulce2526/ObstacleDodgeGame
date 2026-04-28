using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float dropTime = 3f;
    MeshRenderer myMeshRenderer;
    Rigidbody myRigidbody;
    void Start()
    {
                myMeshRenderer = GetComponent<MeshRenderer>();
                myMeshRenderer.enabled = false;
                myRigidbody = GetComponent<Rigidbody>();
                myRigidbody.useGravity = false;
    }

    void Update()
    {
        if (Time.time >= dropTime)
        {
            myMeshRenderer.enabled = true;
            myRigidbody.useGravity = true;
        }
    }
}
