using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ClipGrabbed : MonoBehaviour
{
    private XRBaseInteractable interact;
    public void ClipThrow(SelectEnterEventArgs e)
    {
        interact = e.interactableObject.transform.GetComponent<XRBaseInteractable>();
        for(int i = 0; i< interact.transform.childCount; i++)
        {
            interact.transform.GetChild(i).gameObject.layer = LayerMask.NameToLayer("Grabbed");
        }
        interact.gameObject.layer = LayerMask.NameToLayer("Grabbed");
    }
    public void NoClipping()
    {
        for (int i = 0; i < interact.transform.childCount; i++)
        {
            interact.transform.GetChild(i).gameObject.layer = LayerMask.NameToLayer("Default");
        }
        interact.gameObject.layer = LayerMask.NameToLayer("Default");
    }
}
