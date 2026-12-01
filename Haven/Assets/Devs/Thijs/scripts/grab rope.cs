
    using UnityEngine;
using UnityEngine.InputSystem;

public class RopeGrabber : MonoBehaviour
{
    [SerializeField] private RopeVerlet _rope;
    [SerializeField] private InputActionReference _gripAction;
    [SerializeField] private float _grabRadius = 0.20f;

    private bool _isHolding = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    private void OnEnable()
    {

        if (_gripAction == null || _rope == null)
        {
            Debug.LogError($"[{gameObject.name}] Missing _rope or _gripAction in Inspector!", this);
            return;
        }

        _gripAction.action.Enable();
        _gripAction.action.performed += OnGripPressed;
        _gripAction.action.canceled += OnGripReleased;
    }

    private void OnDisable()
    {
        _gripAction.action.performed -= OnGripPressed;
        _gripAction.action.canceled -= OnGripReleased;
        _rope.ReleaseSegments(transform);
    }

    private void OnGripPressed(InputAction.CallbackContext context)
    {
        Debug.Log($"[{gameObject.name}] Grip button pressed!");

        int index = _rope.GetClosestSegment(transform.position, _grabRadius);

        if (index != -1)
        {
            Debug.Log($"[{gameObject.name}] Grabbed segment {index}!");
            _rope.GrabSegment(index, transform);
            _isHolding = true;
        }
        else
        {
            Debug.Log($"[{gameObject.name}] Pressed grip, but no rope segment was within {_grabRadius}m.");
        }
    }

    private void OnGripReleased(InputAction.CallbackContext context)
    {
        Debug.Log($"[{gameObject.name}] Released rope.");
        _rope.ReleaseSegments(transform);
        _isHolding = false;
    }
}
