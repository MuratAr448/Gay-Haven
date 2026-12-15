using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MinigameZeepokken : MonoBehaviour
{
    public bool miniGameWon = false;
    public int zeepokNedded = 10;
    public List<Zeepok> zeepokkenHave;
    public void CheckMinigame()
    {
        if(zeepokkenHave.Count > zeepokNedded)
        {
            miniGameWon = true;
        }
    }
}
