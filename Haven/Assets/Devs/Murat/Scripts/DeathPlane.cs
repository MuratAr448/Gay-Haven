using Unity.XR.CoreUtils;
using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    [SerializeField] private XROrigin player;
    private void Update()
    {
        if (player.transform.position.y<transform.position.y)
        {
            player.transform.position = Vector3.zero;
        }
    }
}
