using UnityEngine;

public class Mop : MonoBehaviour
{
    private CleaningMinigame minigame;
    void Start()
    {
        minigame = FindFirstObjectByType<CleaningMinigame>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Bucket"))
        {
            if (minigame != null)
            {
                minigame.wetness = 250;
            }
        }
    }
}
