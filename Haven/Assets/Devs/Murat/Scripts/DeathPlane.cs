using Unity.XR.CoreUtils;
using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    [SerializeField] private XROrigin player;
    [SerializeField] private GameObject adze;
    private Vector3 targetAdze;
    [SerializeField] private GameObject mop;
    private Vector3 targetMop;
    private void Start()
    {
        targetAdze = adze.transform.position;
        targetMop = mop.transform.position;
    }
    private void Update()
    {
        if (player.transform.position.y<transform.position.y)
        {
            player.transform.position = Vector3.zero;
        }
        if (adze.transform.position.y < transform.position.y)
        {
            adze.transform.position = targetAdze;
        }
        if (mop.transform.position.y < transform.position.y)
        {
            mop.transform.position = targetMop;
        }
    }
}
