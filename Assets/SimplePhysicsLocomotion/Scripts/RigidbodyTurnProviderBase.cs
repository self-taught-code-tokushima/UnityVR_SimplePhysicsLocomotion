using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

/// <summary>
/// Rigidbody + CapsuleCollider 構成の XR Origin 向けの回転コンポーネントの基底クラス。
/// 共通の入力処理、回転適用、カメラ足元位置計算を提供する。
/// </summary>
public abstract class RigidbodyTurnProviderBase : MonoBehaviour
{
    [SerializeField]
    protected bool m_EnableTurnLeftRight = true;
    
    [Space, Header("Input")]
    [SerializeField]
    protected XRInputValueReader<Vector2> m_LeftHandTurnInput;

    [SerializeField]
    protected XRInputValueReader<Vector2> m_RightHandTurnInput;

    protected Rigidbody m_Rigidbody;
    protected XROrigin m_XROrigin;

    protected virtual void Awake()
    {
        m_XROrigin = GetComponentInParent<XROrigin>();
        if (m_XROrigin != null)
            m_Rigidbody = m_XROrigin.Origin.GetComponent<Rigidbody>();
    }

    protected virtual void OnEnable()
    {
        m_LeftHandTurnInput.EnableDirectActionIfModeUsed();
        m_RightHandTurnInput.EnableDirectActionIfModeUsed();
    }

    protected virtual void OnDisable()
    {
        m_LeftHandTurnInput.DisableDirectActionIfModeUsed();
        m_RightHandTurnInput.DisableDirectActionIfModeUsed();
    }

    /// <summary>
    /// 左右の入力を加算して返す。
    /// </summary>
    protected Vector2 ReadInput()
    {
        var leftHandValue = m_LeftHandTurnInput.ReadValue();
        var rightHandValue = m_RightHandTurnInput.ReadValue();
        return leftHandValue + rightHandValue;
    }

    /// <summary>
    /// カメラ足元をピボットに Rigidbody を回転させる。
    /// </summary>
    /// <param name="turnAmount">回転角度 (deg)</param>
    protected void TurnRig(float turnAmount)
    {
        var origin = m_XROrigin.Origin.transform;
        var pivot = GetBodyGroundWorldPosition();
        var rot = Quaternion.AngleAxis(turnAmount, origin.up);
        m_Rigidbody.MovePosition(pivot + rot * (m_Rigidbody.position - pivot));
        m_Rigidbody.MoveRotation(rot * m_Rigidbody.rotation);
    }

    /// <summary>
    /// カメラ足元のワールド座標を取得する（Origin のローカル Y=0 の位置）。
    /// </summary>
    protected Vector3 GetBodyGroundWorldPosition()
    {
        var bodyLocalPos = m_XROrigin.CameraInOriginSpacePos;
        bodyLocalPos.y = 0f;
        return m_XROrigin.Origin.transform.TransformPoint(bodyLocalPos);
    }
}
