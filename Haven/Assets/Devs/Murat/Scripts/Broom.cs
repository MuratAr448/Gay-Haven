using UnityEngine;

public class Broom : MonoBehaviour
{
    private CleaningMinigame minigame;
    void Start()
    {
        minigame = FindFirstObjectByType<CleaningMinigame>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Bucket"))
        {
            minigame.wetness = 250;
        }
    }
}
