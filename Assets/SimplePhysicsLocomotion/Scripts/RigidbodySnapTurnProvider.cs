using UnityEngine;

/// <summary>
/// Rigidbody + CapsuleCollider 構成の XR Origin 向けのスナップ回転コンポーネント。
/// スティックのしきい値越えを検出し、FixedUpdate() で即座にピボット回転を適用する。
/// </summary>
public class RigidbodySnapTurnProvider : RigidbodyTurnProviderBase
{
    [SerializeField]
    [Tooltip("スナップ回転の角度 (deg)")]
    float m_TurnAmount = 45f;

    [SerializeField]
    [Tooltip("連続スナップを防ぐデバウンス時間 (s)")]
    float m_DebounceTime = 0.5f;

    [SerializeField]
    [Tooltip("スティックを後ろに倒した時に 180° 回転するか")]
    bool m_EnableTurnAround = true;

    const float k_Threshold = 0.5f;

    float m_CurrentTurnAmount;
    float m_DebounceTimer;
    bool m_WasActive;

    protected override void OnDisable()
    {
        base.OnDisable();
        m_CurrentTurnAmount = 0f;
        m_DebounceTimer = 0f;
        m_WasActive = false;
    }

    void Update()
    {
        // デバウンスはカウントダウン
        m_DebounceTimer -= Time.deltaTime;
        
        var input = ReadInput();
        
        var snapAngle = GetTurnAmount(input);
        var isActive = !Mathf.Approximately(snapAngle, 0f);
        
        // 押し続けても連続スナップしない + デバウンスタイムチェック
        if (isActive && !m_WasActive && m_DebounceTimer <= 0f)
        {
            m_CurrentTurnAmount = snapAngle;
            m_DebounceTimer = m_DebounceTime; // タイマーリセット
        }
        
        m_WasActive = isActive;
    }

    void FixedUpdate()
    {
        if (m_Rigidbody == null || Mathf.Approximately(m_CurrentTurnAmount, 0f))
            return;
        
        TurnRig(m_CurrentTurnAmount);
        m_CurrentTurnAmount = 0f;
    }

    float GetTurnAmount(Vector2 input)
    {
        // 後ろ倒しを優先チェック
        if (m_EnableTurnAround && input.y <= -k_Threshold)
            return 180f;
        
        if (m_EnableTurnLeftRight && Mathf.Abs(input.x) >= k_Threshold)
            return Mathf.Sign(input.x) * m_TurnAmount;

        return 0f;
    }
}