using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MinigameCrates : MonoBehaviour
{
    public bool miniGameWon = false;
    public float cratePlacementSide = 1;
    public float cratePlacementY = 1;
    public int cratesNeeded = 5;
    [SerializeField] private List<OrderCrates> crates;
    public List<XRBaseInteractable> collectedCrates;
    private void Start()
    {
        MiniGameCrates();
    }
    private void MiniGameCrates()
    {
        for (int i = 0; i < crates.Count; i++)
        {
            int repos = (int)(crates.Count * 0.5f);
            float placement = cratePlacementSide * i - repos * cratePlacementSide;
            crates[i].transform.position = transform.position + transform.forward * placement;
        }
    }
    private void Update()
    {
        
        if (!miniGameWon)
        {
            WinCheck();
        }
    }
    private void WinCheck()
    {
        int totalCrates = 0;
        for (int i = 0; i < crates.Count; i++)
        {
            totalCrates += crates[i].amountCrates;
        }
        if (totalCrates >= cratesNeeded)
        {
            miniGameWon = true;
        }
    }
}
