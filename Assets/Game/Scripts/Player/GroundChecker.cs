using UnityEngine;

/// <summary>
/// 地面との接触判定を行う
/// </summary>
public class GroundChecker : MonoBehaviour
{
    [SerializeField, Tooltip("プレイヤーの足元")] private Transform _foot;
    [SerializeField, Tooltip("接地判定に使う箱の大きさ")] private Vector2 _size = new(0.8f, 0.1f);
    [SerializeField, Tooltip("地面のレイヤー")] private LayerMask _groundLayer;

    /// <summary>
    /// 地面に触れているかを返すチェッカー
    /// </summary>
    public bool IsTouching =>
        Physics2D.OverlapBox(_foot.position, _size, 0f, _groundLayer) != null;
}