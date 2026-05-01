using UnityEngine;

/// <summary>
/// Rigidbody + CapsuleCollider 構成の XR Origin 向けの連続回転コンポーネント。
/// FixedUpdate() でカメラ足元をピボットに rb.MovePosition + rb.MoveRotation を呼ぶ。
/// </summary>
public class RigidbodyContinuousTurnProvider : RigidbodyTurnProviderBase
{
    [SerializeField]
    [Tooltip("回転速度 (deg/s)")]
    float m_TurnSpeed = 60f;

    Vector2 m_CurrentInput;

    protected override void OnDisable()
    {
        base.OnDisable();
        m_CurrentInput = Vector2.zero;
    }

    void Update()
    {
        m_CurrentInput = ReadInput();
    }

    void FixedUpdate()
    {
        if (m_Rigidbody == null)
            return;

        var turnAmount = GetTurnAmount(m_CurrentInput);
        if (!Mathf.Approximately(turnAmount, 0f))
            TurnRig(turnAmount);
    }

    float GetTurnAmount(Vector2 input)
    {
        if (!m_EnableTurnLeftRight)
            return 0f;
        
        // XRIT の計算式: magnitude を使用して斜め入力時も速く回転
        return input.magnitude * (Mathf.Sign(input.x) * m_TurnSpeed * Time.fixedDeltaTime);
    }
}