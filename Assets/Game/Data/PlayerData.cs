using UnityEngine;

/// <summary>
/// プレイヤーのステータスデータ
/// </summary>
[CreateAssetMenu(fileName = "PlayerData", menuName = "Game/Player Data")]
public class PlayerData : ScriptableObject
{
    [field: SerializeField, Tooltip("ジャンプの高さ")] public float JumpHeight { get; private set; } = 3f;
    [field: SerializeField, Tooltip("空中ジャンプの高さ")] public float AirJumpHeight { get; private set; } = 2.5f;
    [field: SerializeField, Tooltip("空中ジャンプの回数")] public int MaxAirJumps { get; private set; } = 1;
    [field: SerializeField, Range(0f, 1f), Tooltip("離したときに残す上昇速度の割合")] public float JumpCutRate { get; private set; } = 0.5f;
}