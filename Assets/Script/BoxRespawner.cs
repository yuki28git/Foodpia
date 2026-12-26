using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoxFallReset : MonoBehaviour
{
    [SerializeField] private float fallY = -10f;

    private Rigidbody rb;
    private Vector3 startPos;
    private Quaternion startRot;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;
    }

    private void Update()
    {
        if (transform.position.y > fallY) return;
        ResetBox();
    }

    private void ResetBox()
    {
        rb.linearVelocity = Vector3.zero;   // Unity6。Unity2022以前なら rb.velocity
        rb.angularVelocity = Vector3.zero;
        rb.position = startPos;
        rb.rotation = startRot;
    }
}