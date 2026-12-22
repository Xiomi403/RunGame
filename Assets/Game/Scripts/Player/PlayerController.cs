using UnityEngine;

/// <summary>
/// プレイヤーの動作を管理する
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField, Tooltip("入力の受け取り手")] private InputReader _input;
    [SerializeField, Tooltip("プレイヤーのステータスデータ")] private PlayerData _data;
    [SerializeField, Tooltip("ジャンプ動作を担当するクラス")] private PlayerJumper _jumper;
    [SerializeField, Tooltip("地面判定クラス")] private GroundChecker _ground;

    // 空中で跳べる残り回数
    private int _airJumpsLeft;

    // 地面に触れているかつプレイヤーが上昇中ではない場合は地面にいる
    private bool IsGrounded => _ground.IsTouching && !_jumper.IsRising;

    private void OnEnable()
    {
        // 入力イベントを購読
        _input.JumpPressed += OnJumpPressed;
        _input.JumpReleased += OnJumpReleased;

        // プレイヤーの入力を有効にする
        _input.EnablePlayerInput();
    }

    private void OnDisable()
    {
        // 購読した入力イベントを解除
        _input.JumpPressed -= OnJumpPressed;
        _input.JumpReleased -= OnJumpReleased;
    }

    private void FixedUpdate()
    {
        if (IsGrounded)
        {
            // 地面にいる間は空中ジャンプの残り回数を補充
            _airJumpsLeft = _data.MaxAirJumps;
        }
    }

    /// <summary>
    /// ジャンプキーが押された際の処理
    /// </summary>
    private void OnJumpPressed()
    {
        if (IsGrounded)
        {
            // 地面にいる間はジャンプ可能
            _airJumpsLeft = _data.MaxAirJumps;
            _jumper.Jump(_data.JumpHeight);
        }
        else if (_airJumpsLeft > 0)
        {
            // 空中ジャンプ可能回数が残っていればジャンプ可能
            _airJumpsLeft--;
            _jumper.Jump(_data.AirJumpHeight);
        }
    }

    /// <summary>
    /// 途中でジャンプキーが離されたら勢いを削る
    /// </summary>
    private void OnJumpReleased() => _jumper.CutJump(_data.JumpCutRate);
}