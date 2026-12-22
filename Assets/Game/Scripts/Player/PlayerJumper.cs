using UnityEngine;

/// <summary>
/// プレイヤーをジャンプさせる
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerJumper : MonoBehaviour
{
    // プレイヤーの物理挙動用コンポーネント
    private Rigidbody2D _rb;

    /// <summary>
    /// プレイヤーが上昇中か
    /// </summary>
    public bool IsRising => _rb.linearVelocity.y > 0.01f;

    private void Awake()
    {
        // 物理挙動用コンポーネントを取得
        _rb = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// 指定した高さまで跳ぶ
    /// </summary>
    public void Jump(float height)
    {
        // 高さから初速を逆算する (v = √2gh)
        float gravity = Mathf.Abs(Physics2D.gravity.y * _rb.gravityScale);
        SetVelocityY(Mathf.Sqrt(2f * gravity * height));
    }

    /// <summary>
    /// 上昇中にキーが離されたら勢いを削る
    /// </summary>
    public void CutJump(float rate)
    {
        if (IsRising)
        {
            SetVelocityY(_rb.linearVelocity.y * rate);
        }
    }

    /// <summary>
    /// プレイヤーの Y軸の勢いを設定する
    /// </summary>
    private void SetVelocityY(float y) =>
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, y);
}