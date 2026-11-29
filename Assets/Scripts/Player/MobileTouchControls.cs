using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

#if UNITY_ANDROID
/// <summary>
/// Lightweight touch overlay for Android: left-thumb movement, right-thumb camera look,
/// and contextual action buttons. Uses the new Input System; desktop input is unchanged.
/// </summary>
[DisallowMultipleComponent]
public sealed class MobileTouchControls : MonoBehaviour
{
    public Vector2 Move { get; private set; }
    public Vector2 LookDelta { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool SprintHeld { get; private set; }
    public bool InteractPressed { get; private set; }
    public bool DropPressed { get; private set; }
    public bool EchoHeld { get; private set; }

    private int _moveTouch = -1;
    private int _lookTouch = -1;
    private Vector2 _moveOrigin;
    private Vector2 _movePosition;
    private const float JoystickRadius = 105f;

    private Rect JumpRect => NormalizedRect(0.70f, 0.19f, 0.13f, 0.14f);
    private Rect SprintRect => NormalizedRect(0.85f, 0.19f, 0.13f, 0.14f);
    private Rect EchoRect => NormalizedRect(0.55f, 0.035f, 0.13f, 0.14f);
    private Rect InteractRect => NormalizedRect(0.70f, 0.035f, 0.13f, 0.14f);
    private Rect DropRect => NormalizedRect(0.85f, 0.035f, 0.13f, 0.14f);
    private Rect PauseRect => NormalizedRect(0.86f, 0.84f, 0.12f, 0.10f);

    private static Rect NormalizedRect(float x, float y, float w, float h)
        => new Rect(x * Screen.width, (1f - y - h) * Screen.height, w * Screen.width, h * Screen.height);

    private static Vector2 ScreenPoint(TouchControl touch) => touch.position.ReadValue();

    private void Update()
    {
        Move = Vector2.zero;
        LookDelta = Vector2.zero;
        JumpPressed = false;
        InteractPressed = false;
        DropPressed = false;
        SprintHeld = false;
        EchoHeld = false;

        Touchscreen screen = Touchscreen.current;
        if (screen == null || EchoProtocol.UI.MatchMenu.IsOpen)
        {
            _moveTouch = -1;
            _lookTouch = -1;
            return;
        }

        foreach (TouchControl touch in screen.touches)
        {
            int id = touch.touchId.ReadValue();
            TouchPhase phase = touch.phase.ReadValue();
            if (phase == TouchPhase.Ended || phase == TouchPhase.Canceled)
            {
                if (id == _moveTouch) _moveTouch = -1;
                if (id == _lookTouch) _lookTouch = -1;
                continue;
            }
            if (phase == TouchPhase.None || !touch.press.isPressed) continue;

            Vector2 point = ScreenPoint(touch);
            Vector2 guiPoint = new Vector2(point.x, Screen.height - point.y);

            if (PauseRect.Contains(guiPoint))
            {
                if (phase == TouchPhase.Began && EchoProtocol.UI.MatchMenu.Available) EchoProtocol.UI.MatchMenu.Escape();
                continue;
            }
            if (JumpRect.Contains(guiPoint)) { if (phase == TouchPhase.Began) JumpPressed = true; continue; }
            if (SprintRect.Contains(guiPoint)) { SprintHeld = true; continue; }
            if (EchoRect.Contains(guiPoint)) { EchoHeld = true; continue; }
            if (InteractRect.Contains(guiPoint)) { if (phase == TouchPhase.Began) InteractPressed = true; continue; }
            if (DropRect.Contains(guiPoint)) { if (phase == TouchPhase.Began) DropPressed = true; continue; }

            if (point.x < Screen.width * 0.43f)
            {
                if (_moveTouch < 0 && phase == TouchPhase.Began)
                {
                    _moveTouch = id;
                    _moveOrigin = point;
                }
                if (id == _moveTouch)
                {
                    _movePosition = point;
                    Vector2 offset = Vector2.ClampMagnitude((_movePosition - _moveOrigin) / JoystickRadius, 1f);
                    Move = offset;
                }
            }
            else if (_lookTouch < 0 && phase == TouchPhase.Began)
            {
                _lookTouch = id;
            }

            if (id == _lookTouch) LookDelta += touch.delta.ReadValue();
        }
    }

    private void OnGUI()
    {
        if (!enabled || EchoProtocol.UI.MatchMenu.IsOpen) return;
        float scale = Mathf.Clamp(Screen.width / 900f, 0.7f, 1.35f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float radius = JoystickRadius * scale;
        Vector2 center = _moveTouch >= 0 ? _moveOrigin : new Vector2(Screen.width * 0.20f, Screen.height * 0.22f);
        Rect baseRect = new Rect((center.x - radius) / scale, (Screen.height - center.y - radius) / scale, radius * 2f / scale, radius * 2f / scale);
        GUI.color = new Color(0.75f, 0.85f, 1f, 0.22f);
        GUI.Box(baseRect, "MOVE");
        if (_moveTouch >= 0)
        {
            Vector2 knob = Vector2.ClampMagnitude(_movePosition - _moveOrigin, JoystickRadius);
            Rect knobRect = new Rect((center.x + knob.x - 28f) / scale, (Screen.height - center.y - knob.y - 28f) / scale, 56f / scale, 56f / scale);
            GUI.Box(knobRect, "");
        }

        DrawButton(JumpRect, "JUMP");
        DrawButton(SprintRect, "RUN");
        DrawButton(EchoRect, "ECHO");
        DrawButton(InteractRect, "USE");
        DrawButton(DropRect, "DROP");
        DrawButton(PauseRect, "PAUSE");
        GUI.color = Color.white;
        GUI.matrix = Matrix4x4.identity;
    }

    private static void DrawButton(Rect rect, string label)
    {
        GUI.color = new Color(0.75f, 0.85f, 1f, 0.32f);
        GUI.Box(rect, label);
    }
}
#endif
