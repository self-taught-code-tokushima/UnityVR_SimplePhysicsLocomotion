using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

/// <summary>
/// Rigidbody + CapsuleCollider 構成の XR Origin 向けのジャンプコンポーネント。
/// CapsuleCollider 底部の CheckSphere で接地判定し、FixedUpdate() で AddForce(Impulse) を適用する。
/// </summary>
public class RigidbodyJumpProvider : MonoBehaviour
{
    [SerializeField]
    [Tooltip("ジャンプ力 (Impulse)")]
    float m_JumpForce = 5f;

    [SerializeField]
    [Tooltip("接地と判定するレイヤー")]
    LayerMask m_GroundLayerMask = ~0;

    [SerializeField]
    [Tooltip("接地判定の追加マージン")]
    float m_GroundCheckDistance = 0.05f;

    [Space, Header("Input")]
    [SerializeField]
    [Tooltip("Input data that will be used to perform a jump.")]
    XRInputButtonReader m_JumpInput = new XRInputButtonReader("Jump");

    /// <summary>
    /// Input data that will be used to perform a jump.
    /// If the source is an Input Action, it must have a button-like interaction where phase equals performed when pressed.
    /// Typically a <see cref="UnityEngine.InputSystem.Controls.ButtonControl"/> Control or a Value type action with a Press interaction.
    /// </summary>
    public XRInputButtonReader jumpInput
    {
        get => m_JumpInput;
        set => XRInputReaderUtility.SetInputProperty(ref m_JumpInput, value, this);
    }

    Rigidbody m_Rigidbody;
    XROrigin m_XROrigin;
    CapsuleCollider m_CapsuleCollider;
    bool m_JumpRequested;

    void Awake()
    {
        m_XROrigin = GetComponentInParent<XROrigin>();
        if (m_XROrigin != null)
        {
            m_Rigidbody = m_XROrigin.Origin.GetComponent<Rigidbody>();
            m_CapsuleCollider = m_XROrigin.Origin.GetComponent<CapsuleCollider>();
        }
    }

    void OnEnable()
    {
        m_JumpInput.EnableDirectActionIfModeUsed();
    }

    void OnDisable()
    {
        m_JumpInput.DisableDirectActionIfModeUsed();
        m_JumpRequested = false;
    }

    void Update()
    {
        // ボタンが押された瞬間にジャンプリクエストを立てる
        if (m_JumpInput.ReadWasPerformedThisFrame())
            m_JumpRequested = true;
    }

    void FixedUpdate()
    {
        if (m_Rigidbody == null)
            return;

        if (m_JumpRequested && IsGrounded())
            m_Rigidbody.AddForce(m_XROrigin.Origin.transform.up * m_JumpForce, ForceMode.Impulse);

        // 接地有無に関わらずリセット（空中での押し直しは Update() で再検出）
        m_JumpRequested = false;
    }

    bool IsGrounded()
    {
        if (m_CapsuleCollider == null)
            return false;

        var origin = m_XROrigin.Origin.transform;
        // CapsuleCollider の底部球の中心をワールド座標で計算
        var center = origin.TransformPoint(m_CapsuleCollider.center);
        var bottomCenter = center - origin.up * (m_CapsuleCollider.height / 2f - m_CapsuleCollider.radius);

        return Physics.CheckSphere(
            bottomCenter,
            m_CapsuleCollider.radius + m_GroundCheckDistance,
            m_GroundLayerMask,
            QueryTriggerInteraction.Ignore
        );
    }
}
