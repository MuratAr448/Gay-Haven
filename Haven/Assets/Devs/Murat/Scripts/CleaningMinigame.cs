using System.Collections.Generic;
using UnityEngine;

public class CleaningMinigame : MonoBehaviour
{
    public bool miniGameWon = false;
    [SerializeField] private int dirtySpots = 10;
    [SerializeField] private int haveCleaned = 0;
    public List<DirtySpots> dirtyList;
    public float wetness = 250;
    public void CheckMinigame()
    {
        haveCleaned++;
        if (haveCleaned > dirtySpots)
        {
            miniGameWon = true;
        }
    }
    public void LoseWetness()
    {
        float rand = Random.Range(0.5f, 1.5f);
        wetness-=rand;
    }
}
