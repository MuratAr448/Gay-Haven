using UnityEngine;

public class DirtySpots : MonoBehaviour
{
    private Material material;
    private float Transparantcy = 1.0f;
    private CleaningMinigame minigame;
    void Start()
    {
        minigame = FindFirstObjectByType<CleaningMinigame>();
        MeshRenderer mr = GetComponent<MeshRenderer>();
        material = mr.material;
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.transform.CompareTag("broom")&& minigame.wetness>0)
        {
            Transparantcy -= 0.45f * Time.deltaTime;
            if(minigame != null)
            {
                minigame.LoseWetness();
            }
            
            material.color = new Color(material.color.r, material.color.g, material.color.b, Transparantcy);
            if (Transparantcy < 0.5f)
            {
                if (minigame != null)
                {
                    if (!minigame.dirtyList.Contains(this))
                    {
                        minigame.dirtyList.Add(this);
                        minigame.CheckMinigame();
                    }
                }
                Destroy(gameObject, Time.deltaTime);
            }
        }
    }
}
