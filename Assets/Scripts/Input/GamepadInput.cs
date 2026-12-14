using UnityEngine;
using UnityEngine.InputSystem;

namespace VRHandGame
{
    /// <summary>
    /// Polls every connected gamepad (DualShock 4, DualSense, Joy-Cons, Pro Controller, Xbox...).
    /// Applies deadzone/sensitivity from settings and supports remappable jump/grab buttons.
    /// Keyboard fallback for editor testing: WASD, Q/E, Space, G, Tab, R, Esc.
    /// </summary>
    public class GamepadInput : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public float Turn { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool GrabHeld { get; private set; }
        public bool GrabPressed { get; private set; }
        public bool GrabReleased { get; private set; }
        public bool MenuPressed { get; private set; }
        public bool BackPressed { get; private set; }
        public bool RecenterPressed { get; private set; }
        public bool SnapLeftPressed { get; private set; }
        public bool SnapRightPressed { get; private set; }
        public bool SnapLeftHeld { get; private set; }
        public bool SnapRightHeld { get; private set; }
        public bool SprintHeld { get; private set; }

        void Update()
        {
            var s = SettingsManager.Current;
            Vector2 move = Vector2.zero; float turn = 0f;
            bool jump = false, grabH = false, grabP = false, grabR = false, menu = false, back = false,
                 recenter = false, slP = false, srP = false, slH = false, srH = false, sprint = false;

            foreach (var pad in Gamepad.all)
            {
                move += pad.leftStick.ReadValue();
                turn += pad.rightStick.ReadValue().x;
                var jb = pad[s.jumpButton]; var gb = pad[s.grabButton];
                jump |= jb.wasPressedThisFrame;
                grabH |= gb.isPressed; grabP |= gb.wasPressedThisFrame; grabR |= gb.wasReleasedThisFrame;
                menu |= pad.startButton.wasPressedThisFrame;
                back |= pad.buttonEast.wasPressedThisFrame;
                recenter |= pad.selectButton.wasPressedThisFrame;
                slP |= pad.leftShoulder.wasPressedThisFrame; srP |= pad.rightShoulder.wasPressedThisFrame;
                slH |= pad.leftShoulder.isPressed; srH |= pad.rightShoulder.isPressed;
                sprint |= pad.leftStickButton.isPressed;
            }

            var kb = Keyboard.current;
            if (kb != null)
            {
                move += new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0),
                                    (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
                jump |= kb.spaceKey.wasPressedThisFrame;
                grabH |= kb.gKey.isPressed; grabP |= kb.gKey.wasPressedThisFrame; grabR |= kb.gKey.wasReleasedThisFrame;
                menu |= kb.tabKey.wasPressedThisFrame;
                back |= kb.escapeKey.wasPressedThisFrame;
                recenter |= kb.rKey.wasPressedThisFrame;
                slP |= kb.qKey.wasPressedThisFrame; srP |= kb.eKey.wasPressedThisFrame;
                slH |= kb.qKey.isPressed; srH |= kb.eKey.isPressed;
                sprint |= kb.leftShiftKey.isPressed;
            }

            Move = Shape(move, s);
            Turn = Shape(new Vector2(turn, 0f), s).x;
            JumpPressed = jump; GrabHeld = grabH; GrabPressed = grabP; GrabReleased = grabR;
            MenuPressed = menu; BackPressed = back; RecenterPressed = recenter;
            SnapLeftPressed = slP; SnapRightPressed = srP; SnapLeftHeld = slH; SnapRightHeld = srH;
            SprintHeld = sprint;
        }

        static Vector2 Shape(Vector2 v, GameSettings s)
        {
            float mag = v.magnitude;
            float dz = Mathf.Clamp(s.stickDeadzone, 0f, 0.9f);
            if (mag < dz) return Vector2.zero;
            v = v.normalized * ((mag - dz) / (1f - dz));
            v *= s.stickSensitivity;
            return Vector2.ClampMagnitude(v, 1f);
        }
    }
}
