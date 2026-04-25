using UnityEngine;

public class Scorer : MonoBehaviour
{
    int score =0;
    void OnCollisionEnter(Collision other) {
        score++;
        Debug.Log("Score: " + score);
    }
}
