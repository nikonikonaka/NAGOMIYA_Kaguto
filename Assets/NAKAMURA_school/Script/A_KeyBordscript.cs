using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class KeyboardController : MonoBehaviour
{
    [Header("操作対象（どちらか片方を設定）")]
    public Player1_con player1;
    public Player2_con player2;

    [Header("左スティック")]
    public Key leftKey = Key.A;
    public Key rightKey = Key.D;
    public Key upKey = Key.W;
    public Key downKey = Key.S;

    [Header("右スティック")]
    public Key rightStickLeft = Key.J;
    public Key rightStickRight = Key.L;
    public Key rightStickUp = Key.I;
    public Key rightStickDown = Key.K;

    [Header("ABXYボタン")]
    public Key buttonA = Key.Space;
    public Key buttonB = Key.E;
    public Key buttonX = Key.Q;
    public Key buttonY = Key.R;

    [Header("L / R ボタン")]
    public Key buttonL = Key.Z;
    public Key buttonR = Key.C;

    [Header("ZL / ZR ボタン")]
    public Key buttonZL = Key.LeftShift;
    public Key buttonZR = Key.RightShift;

    [Header("その他")]
    public Key buttonPlus = Key.Enter;
    public Key buttonMinus = Key.Backspace;

    [Header("スティック押し込み")]
    public Key buttonLeftStick = Key.F;
    public Key buttonRightStick = Key.H;

    [Header("十字キー")]
    public Key dpadUp = Key.UpArrow;
    public Key dpadDown = Key.DownArrow;
    public Key dpadLeft = Key.LeftArrow;
    public Key dpadRight = Key.RightArrow;

    private Gamepad virtualPad;

    void Start()
    {
        if (player1 == null && player2 == null)
        {
            Debug.LogError(
                "KeyboardController: Player1かPlayer2を設定してください"
            );

            enabled = false;
            return;
        }

        if (player1 != null && player2 != null)
        {
            Debug.LogError(
                "KeyboardController: Player1とPlayer2は同時に設定できません"
            );

            enabled = false;
            return;
        }

        // 仮想ゲームパッド作成
        virtualPad = InputSystem.AddDevice<Gamepad>();

        // 操作対象に登録
        if (player1 != null)
        {
            player1.SetPad(virtualPad);
        }
        else if (player2 != null)
        {
            player2.SetPad(virtualPad);
        }
    }

    void Update()
    {
        if (virtualPad == null)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        // ゲームパッドの入力状態を作成
        GamepadState state = new GamepadState();

        // =========================
        // 左スティック
        // =========================

        float horizontal = 0f;
        float vertical = 0f;

        if (Pressed(keyboard, leftKey))
            horizontal -= 1f;

        if (Pressed(keyboard, rightKey))
            horizontal += 1f;

        if (Pressed(keyboard, upKey))
            vertical += 1f;

        if (Pressed(keyboard, downKey))
            vertical -= 1f;

        state.leftStick = new Vector2(
            horizontal,
            vertical
        );

        // =========================
        // 右スティック
        // =========================

        float rightHorizontal = 0f;
        float rightVertical = 0f;

        if (Pressed(keyboard, rightStickLeft))
            rightHorizontal -= 1f;

        if (Pressed(keyboard, rightStickRight))
            rightHorizontal += 1f;

        if (Pressed(keyboard, rightStickUp))
            rightVertical += 1f;

        if (Pressed(keyboard, rightStickDown))
            rightVertical -= 1f;

        state.rightStick = new Vector2(
            rightHorizontal,
            rightVertical
        );

        // =========================
        // ABXY
        // =========================

        SetButton(
            ref state,
            GamepadButton.South,
            keyboard,
            buttonA
        );

        SetButton(
            ref state,
            GamepadButton.East,
            keyboard,
            buttonB
        );

        SetButton(
            ref state,
            GamepadButton.West,
            keyboard,
            buttonX
        );

        SetButton(
            ref state,
            GamepadButton.North,
            keyboard,
            buttonY
        );

        // =========================
        // L / R
        // =========================

        SetButton(
            ref state,
            GamepadButton.LeftShoulder,
            keyboard,
            buttonL
        );

        SetButton(
            ref state,
            GamepadButton.RightShoulder,
            keyboard,
            buttonR
        );

        // =========================
        // ZL / ZR
        // =========================

        state.leftTrigger =
            Pressed(keyboard, buttonZL) ? 1f : 0f;

        state.rightTrigger =
            Pressed(keyboard, buttonZR) ? 1f : 0f;

        // =========================
        // + / -
        // =========================

        SetButton(
            ref state,
            GamepadButton.Start,
            keyboard,
            buttonPlus
        );

        SetButton(
            ref state,
            GamepadButton.Select,
            keyboard,
            buttonMinus
        );

        // =========================
        // スティック押し込み
        // =========================

        SetButton(
            ref state,
            GamepadButton.LeftStick,
            keyboard,
            buttonLeftStick
        );

        SetButton(
            ref state,
            GamepadButton.RightStick,
            keyboard,
            buttonRightStick
        );

        // =========================
        // 十字キー
        // =========================

        SetButton(
            ref state,
            GamepadButton.DpadUp,
            keyboard,
            dpadUp
        );

        SetButton(
            ref state,
            GamepadButton.DpadDown,
            keyboard,
            dpadDown
        );

        SetButton(
            ref state,
            GamepadButton.DpadLeft,
            keyboard,
            dpadLeft
        );

        SetButton(
            ref state,
            GamepadButton.DpadRight,
            keyboard,
            dpadRight
        );

        // =========================
        // 入力をまとめて送信
        // =========================

        InputSystem.QueueStateEvent(
            virtualPad,
            state
        );
    }

    // キーが押されているか確認
    bool Pressed(Keyboard keyboard, Key key)
    {
        if (key == Key.None)
            return false;

        return keyboard[key].isPressed;
    }

    // ゲームパッドボタン設定
    void SetButton(
        ref GamepadState state,
        GamepadButton button,
        Keyboard keyboard,
        Key key
    )
    {
        if (Pressed(keyboard, key))
        {
            state = state.WithButton(
                button,
                true
            );
        }
    }

    void OnDestroy()
    {
        if (virtualPad != null && virtualPad.added)
        {
            InputSystem.RemoveDevice(
                virtualPad
            );
        }
    }
}