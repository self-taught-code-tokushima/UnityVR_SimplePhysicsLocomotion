using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

/// <summary>
/// Rigidbody + CapsuleCollider 構成の XR Origin 向け移動コンポーネント。
/// XRIT の LocomotionMediator を使用せず、FixedUpdate() で直接 Rigidbody.linearVelocity を操作する。
/// 重力・衝突処理は物理エンジンに委ねる（Y 速度は上書きしない）。
/// </summary>
public class RigidbodyMoveProvider : MonoBehaviour
{
    public enum MovementDirection
    {
        HeadRelative,
        HandRelative,
    }

    [SerializeField] [Tooltip("移動速度 (m/s)")]
    float m_MoveSpeed = 2.5f;

    [SerializeField] [Tooltip("横移動（ストレイフ）を有効にするか")]
    bool m_EnableStrafe = true;

    [Space, Header("Movement Direction")] [SerializeField] [Tooltip("頭（カメラ）の Transform。未設定時は XROrigin のカメラを自動取得する。")]
    Transform m_HeadTransform;

    [SerializeField] [Tooltip("左手コントローラーの Transform。HandRelative 選択時に使用する。")]
    Transform m_LeftControllerTransform;

    [SerializeField] [Tooltip("右手コントローラーの Transform。HandRelative 選択時に使用する。")]
    Transform m_RightControllerTransform;

    [SerializeField] [Tooltip("左スティック入力の移動方向基準")]
    MovementDirection m_LeftHandMovementDirection = MovementDirection.HeadRelative;

    [SerializeField] [Tooltip("右スティック入力の移動方向基準")]
    MovementDirection m_RightHandMovementDirection = MovementDirection.HeadRelative;

    [Space, Header("Input")] [SerializeField]
    XRInputValueReader<Vector2> m_LeftHandMoveInput = new XRInputValueReader<Vector2>("Left Hand Move");

    [SerializeField]
    XRInputValueReader<Vector2> m_RightHandMoveInput = new XRInputValueReader<Vector2>("Right Hand Move");

    Rigidbody m_Rigidbody;
    XROrigin m_XROrigin;

    Vector3 m_DesiredHorizontalVelocity;

    void Awake()
    {
        m_XROrigin = GetComponentInParent<XROrigin>();
        if (m_XROrigin != null)
            m_Rigidbody = m_XROrigin.Origin.GetComponent<Rigidbody>();

        if (m_HeadTransform == null && m_XROrigin != null)
            m_HeadTransform = m_XROrigin.Camera.transform;
    }

    void OnEnable()
    {
        m_LeftHandMoveInput.EnableDirectActionIfModeUsed();
        m_RightHandMoveInput.EnableDirectActionIfModeUsed();
    }

    void OnDisable()
    {
        m_LeftHandMoveInput.DisableDirectActionIfModeUsed();
        m_RightHandMoveInput.DisableDirectActionIfModeUsed();
        m_DesiredHorizontalVelocity = Vector3.zero;
    }

    void Update()
    {
        if (m_Rigidbody == null)
            return;

        var input = ReadInput();
        m_DesiredHorizontalVelocity = ComputeDesiredMove(input);
    }

    Vector2 ReadInput()
    {
        return m_LeftHandMoveInput.ReadValue() + m_RightHandMoveInput.ReadValue();
    }

    void FixedUpdate()
    {
        if (m_Rigidbody == null)
            return;

        // XZ のみ上書き。Y（重力・ジャンプ）は物理エンジンに委ねる。
        var v = m_Rigidbody.linearVelocity;
        v.x = m_DesiredHorizontalVelocity.x;
        v.z = m_DesiredHorizontalVelocity.z;
        m_Rigidbody.linearVelocity = v;
    }

    Vector3 ComputeDesiredMove(Vector2 input)
    {
        if (input == Vector2.zero)
            return Vector3.zero;

        // DynamicMoveProvider と同じロジック: 入力量に応じて左右の基準をブレンド
        var leftHandValue = m_LeftHandMoveInput.ReadValue();
        var rightHandValue = m_RightHandMoveInput.ReadValue();
        
        var leftSqr = leftHandValue.sqrMagnitude;
        var rightSqr = rightHandValue.sqrMagnitude;
        
        var totalSqrMagnitude = leftSqr + rightSqr;
        var leftHandBlend =  0.5f;
        if (totalSqrMagnitude > Mathf.Epsilon)
            leftHandBlend = leftSqr / totalSqrMagnitude;

        var leftRot = GetSourceRotation(m_LeftHandMovementDirection, m_LeftControllerTransform);
        var rightRot = GetSourceRotation(m_RightHandMovementDirection, m_RightControllerTransform);
        // 入力の割合（ここでは左の割合) を使って、右手と左手の回転のどちらを重視するかを決定
        var combinedRotation = Quaternion.Slerp(rightRot, leftRot, leftHandBlend);
        
        // == ここまでは DynamicMoveProvider の処理 == 
        
        // == これ以降は ContinuousMoveProvider の処理 == 
        
        var inputForwardInWorldSpace = combinedRotation * Vector3.forward;

        var originTransform = m_XROrigin.Origin.transform;
        var originUp = originTransform.up;

        // forward が up と平行な場合（真上/真下を向いた時）の特殊処理
        if (Mathf.Approximately(Mathf.Abs(Vector3.Dot(inputForwardInWorldSpace, originUp)), 1f))
            inputForwardInWorldSpace = combinedRotation * Vector3.down;

        // XROrigin の up 平面に投影して水平方向の forward を得る
        var inputForwardProjectedInWorldSpace = Vector3.ProjectOnPlane(inputForwardInWorldSpace, originUp);
        var forwardRotation = Quaternion.FromToRotation(originTransform.forward, inputForwardProjectedInWorldSpace);

        // 入力ベクトルに回転を掛けて速度を得る
        var inputMove = Vector3.ClampMagnitude(
            new Vector3(m_EnableStrafe ? input.x : 0f, 0f, input.y), 1f);

        var velocityInRigSpace = forwardRotation * inputMove * m_MoveSpeed;
        return originTransform.TransformDirection(velocityInRigSpace);
    }

    // DynamicMoveProvider では Pose を取得しているが、Position を使わないので Rotation のみとしている
    Quaternion GetSourceRotation(MovementDirection direction, Transform controllerTransform)
    {
        switch (direction)
        {
            case MovementDirection.HeadRelative:
                if (m_HeadTransform != null)
                    return m_HeadTransform.rotation;
                break;
            case MovementDirection.HandRelative:
                if (controllerTransform != null)
                    return controllerTransform.rotation;
                break;
            default:
                Assert.IsTrue(false, $"Unhandled {nameof(MovementDirection)}={direction}");
                break;
        }
        
        return Quaternion.identity;
    }
}