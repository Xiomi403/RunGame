using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーの入力を受け取り利用者に渡す
/// </summary>
[CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
public class InputReader : ScriptableObject, GameInput.IPlayerActions, GameInput.IUIActions
{
    // ===== 利用側に公開する意味づけされた入力=====
    /// <summary> ジャンプを押した </summary>
    public event Action JumpPressed;
    /// <summary> ジャンプを離した </summary>
    public event Action JumpReleased;
    /// <summary> 攻撃を押した </summary>
    public event Action AttackPressed;
    /// <summary> ポーズを押した </summary>
    public event Action PausePressed;
    /// <summary> キャンセルを押した </summary>
    public event Action CancelPressed;

    /// <summary>
    /// Input Actions アセットから自動生成された、Action Map とアクションの集合。
    /// 内部でアセットの複製を保持している。
    /// </summary>
    private GameInput _input;

    private void OnEnable()
    {
        // アセットの複製を生まないように未作成の時だけ作成とコールバック登録を行う
        if (_input == null)
        {
            _input = new GameInput();
            _input.Player.SetCallbacks(this);
            _input.UI.SetCallbacks(this);
        }
        // 生成直後はすべての入力が無効状態なのでプレイヤーの入力を有効にする
        EnablePlayerInput();
    }

    // Action は明示的に Disable しない限り有効なまま残るためアセットがアンロードされる時に入力を止める
    private void OnDisable() => DisableAllInput();


    // ===== モード切り替え (有効にするのは片方だけ) =====
    /// <summary>
    /// Player 操作を有効化
    /// </summary>
    public void EnablePlayerInput()
    {
        _input.UI.Disable();
        _input.Player.Enable();
    }

    /// <summary>
    /// UI 操作を有効化
    /// </summary>
    public void EnableUIInput()
    {
        _input.Player.Disable();
        _input.UI.Enable();
    }

    /// <summary>
    /// すべての入力を無効化
    /// </summary>
    public void DisableAllInput()
    {
        _input.Player.Disable();
        _input.UI.Disable();
    }


    // ===== Player Map のコールバック =====
    /// <summary>
    /// Jump に対応する入力があった際にイベントを通知する
    /// </summary>
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            JumpPressed?.Invoke();
        }
        else if (context.canceled)
        {
            JumpReleased?.Invoke();
        }
    }

    /// <summary>
    /// Attack に対応する入力があった際にイベントを通知する
    /// </summary>
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            AttackPressed?.Invoke();
        }
    }

    /// <summary>
    /// Pause に対応する入力があった際にイベントを通知する
    /// </summary>
    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            PausePressed?.Invoke();
        }
    }


    // ===== UI Map のコールバック =====
    /// <summary> Navigate は EventSystem に任せるため空実装 </summary>
    public void OnNavigate(InputAction.CallbackContext context) { }
    /// <summary> Submit は EventSystem に任せるため空実装 </summary>
    public void OnSubmit(InputAction.CallbackContext context) { }
    /// <summary> Point は EventSystem に任せるため空実装 </summary>
    public void OnPoint(InputAction.CallbackContext context) { }
    /// <summary> Click は EventSystem に任せるため空実装 </summary>
    public void OnClick(InputAction.CallbackContext context) { }

    /// <summary> Cansel に対応する入力があった際にイベントを通知する </summary>
    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.performed) CancelPressed?.Invoke();
    }
}
