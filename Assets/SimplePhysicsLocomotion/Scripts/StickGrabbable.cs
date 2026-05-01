using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class StickGrabbable : MonoBehaviour
{
    public bool IsGrabbed { get; private set; }

    Rigidbody rb;
    FixedJoint joint;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void AttachTo(Rigidbody handRigidbody)
    {
        if (IsGrabbed) return;

        joint = gameObject.AddComponent<FixedJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedBody = handRigidbody;
        joint.connectedAnchor = handRigidbody.transform.InverseTransformPoint(transform.position);
        joint.breakForce = Mathf.Infinity;
        joint.breakTorque = Mathf.Infinity;

        rb.useGravity = false;
        IsGrabbed = true;
    }

    public void ReleaseWith(Vector3 velocity, Vector3 angularVelocity)
    {
        if (!IsGrabbed) return;

        if (joint != null)
        {
            Destroy(joint);
            joint = null;
        }

        rb.useGravity = true;
        rb.linearVelocity = velocity;
        rb.angularVelocity = angularVelocity;
        IsGrabbed = false;
    }
}
