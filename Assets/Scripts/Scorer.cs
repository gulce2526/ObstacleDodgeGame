using UnityEngine;

public class Scorer : MonoBehaviour
{
    int score =0;
    void OnCollisionEnter(Collision other) {

        if (other.gameObject.tag != "Hit")
        {
            score++;
            Debug.Log("Score: " + score);
        }
    }
}