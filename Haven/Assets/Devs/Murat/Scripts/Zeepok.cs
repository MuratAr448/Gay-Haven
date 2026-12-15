using UnityEngine;

public class Zeepok : MonoBehaviour
{
    private MinigameZeepokken minigame;
    private void Start()
    {
        minigame = FindFirstObjectByType<MinigameZeepokken>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Adze"))
        {
            gameObject.GetComponent<Rigidbody>().isKinematic = false;
            if (!minigame.zeepokkenHave.Contains(this))
            {
                if (minigame != null)
                {
                    minigame.zeepokkenHave.Add(this);
                    minigame.CheckMinigame();
                }
            }
            Destroy(gameObject,5);
        }
    }
}
