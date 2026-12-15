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
            Rigidbody RB = gameObject.GetComponent<Rigidbody>();
            RB.constraints = RigidbodyConstraints.None;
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
