using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour

{


    private void OnCollisionEnter(Collision collison)
    {
        GetComponent<MeshRenderer>().material.color = Color.blue;
        Debug.Log("Something hit me!");
    }

}
