using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

/// <summary>
/// Rigidbody ベースの GrabMove コンポーネント。Grip 入力で m_GrabLayers のコライダーを掴み、
/// FixedJoint を使って手を掴んだ点に固定する。
/// ConfigurableJoint チェーン経由で XR Origin が引き寄せられることで Climb / GrabMove を実現する。
/// </summary>
public class RigidbodyPhysicsGrab : MonoBehaviour
{
    [SerializeField]
    [Tooltip("グラブ検出球の半径 (m)")]
    float m_GrabRadius = 0.1f;

    [SerializeField]
    [Tooltip("グラブ対象のレイヤー")]
    LayerMask m_GrabLayers;

    // [SerializeField]
    [Tooltip("グラブ中に無効化する MoveProvider")]
    RigidbodyMoveProvider m_MoveProvider;

    [Space, Header("Input")]
    [SerializeField]
    XRInputButtonReader m_SelectInput = new("Select Value");

    Rigidbody m_HandRigidbody;
    FixedJoint m_GrabJoint;
    Rigidbody m_KinematicAnchor;
    bool m_IsGrabbing;
    bool m_WasPressed;

    void Awake()
    {
        m_HandRigidbody = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        m_SelectInput.EnableDirectActionIfModeUsed();
    }

    void OnDisable()
    {
        m_SelectInput.DisableDirectActionIfModeUsed();
        Release();
    }

    void Update()
    {
        var pressed = m_SelectInput.ReadIsPerformed();

        if (pressed && !m_WasPressed && !m_IsGrabbing)
            TryGrab();
        else if (!pressed && m_WasPressed && m_IsGrabbing)
            Release();

        m_WasPressed = pressed;
    }
    
    void TryGrab()
    {
        var overlaps = new Collider[8];
        var size = Physics.OverlapSphereNonAlloc(m_HandRigidbody.position, m_GrabRadius, overlaps, m_GrabLayers, QueryTriggerInteraction.Ignore);

        if (size == 0)
            return;

        Collider nearest = null;
        var minDist = float.MaxValue;
        for (var i = 0; i < size; i++)
        {
            var col = overlaps[i];
            var dist = (col.ClosestPoint(m_HandRigidbody.position) - m_HandRigidbody.position).sqrMagnitude;
            if (dist < minDist)
            {
                minDist = dist;
                nearest = col;
            }
        }

        var targetRb = nearest?.attachedRigidbody;
        if (targetRb == null)
        {
            var anchor = new GameObject("GrabAnchor")
            {
                transform =
                {
                    position = m_HandRigidbody.position
                }
            };
            targetRb = anchor.AddComponent<Rigidbody>();
            targetRb.isKinematic = true;
            m_KinematicAnchor = targetRb;
        }

        m_GrabJoint = m_HandRigidbody.gameObject.AddComponent<FixedJoint>();
        m_GrabJoint.connectedBody = targetRb;
        m_GrabJoint.breakForce = Mathf.Infinity;
        m_GrabJoint.breakTorque = Mathf.Infinity;

        if (m_MoveProvider)
            m_MoveProvider.enabled = false;

        m_IsGrabbing = true;
    }

    void Release()
    {
        if (m_GrabJoint)
        {
            Destroy(m_GrabJoint);
            m_GrabJoint = null;
        }

        if (m_KinematicAnchor)
        {
            Destroy(m_KinematicAnchor.gameObject);
            m_KinematicAnchor = null;
        }

        if (m_MoveProvider)
            m_MoveProvider.enabled = true;

        m_IsGrabbing = false;
    }
}
