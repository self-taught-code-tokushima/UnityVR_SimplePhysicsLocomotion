using UnityEngine;

public class RigidbodyHandBinder : MonoBehaviour
{
    [SerializeField]
    Transform HandController; // TrackedPoseDriver のついている Hand Controller
    [SerializeField]
    ConfigurableJoint HandJoint;
    
    private void FixedUpdate()
    {
        HandJoint.targetPosition = HandController.localPosition;
        HandJoint.targetRotation = HandController.localRotation;
    }
}
