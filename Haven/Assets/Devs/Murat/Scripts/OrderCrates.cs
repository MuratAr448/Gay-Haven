using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class OrderCrates : MonoBehaviour
{
    [SerializeField] private List<XRSocketInteractor> socets;
    [SerializeField] private InteractionLayerMask layerMask;
    public int amountCrates = 0;
    private MinigameCrates minigameCrates;
    private void Start()
    {
        minigameCrates = GetComponentInParent<MinigameCrates>();
        for (int i = 0; i < socets.Count; i++)
        {
            socets[i].socketActive = false;
        }
        socets[0].socketActive = true;
    }
    private void Update()
    {
        MiniGameCrates();
    }
    private void MiniGameCrates()
    {
         
        float cratePlacement = minigameCrates.cratePlacementY;
        float repos = 0;//cratePlacement * 0.5f;
        for (int i = 0; i < socets.Count; i++)
        {
            socets[i].transform.position = transform.position + Vector3.up * (cratePlacement * i + repos);
            socets[i].GetComponent<SphereCollider>().radius = repos * 0.9f;
        }
    }
    public void IncreaseCrates(SelectEnterEventArgs e)
    {
        XRBaseInteractable interact = e.interactableObject.transform.GetComponent<XRBaseInteractable>();
        if (!minigameCrates.collectedCrates.Contains(interact))
        {
            minigameCrates.collectedCrates.Add(interact);
            interact.interactionLayers = layerMask.value;
            amountCrates += 1;
            if (socets.Count > amountCrates)
            {
                socets[amountCrates].socketActive = true;
            }

        }
    }
}
