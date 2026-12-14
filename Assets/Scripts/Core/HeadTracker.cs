using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace VRHandGame
{
    /// <summary>
    /// Drives the head camera rotation. Priority:
    ///   1) XR HMD pose (Cardboard plugin, uses the phone gyroscope)
    ///   2) Raw gyroscope via AttitudeSensor (fallback, with smoothing) - if "Gyro" is enabled
    ///   3) Editor only: hold right mouse button to look around
    /// </summary>
    public class HeadTracker : MonoBehaviour
    {
        public Transform head;
        public GamepadInput input;
        public float eyeHeight = 1.6f;

        Quaternion smoothed = Quaternion.identity, lastRaw = Quaternion.identity;
        bool hasSmoothed;
        float yawOffset, editorYaw, editorPitch;

        void OnEnable() { EnableSensors(); InputSystem.onDeviceChange += OnDeviceChange; }
        void OnDisable() { InputSystem.onDeviceChange -= OnDeviceChange; }

        void OnDeviceChange(InputDevice d, InputDeviceChange c)
        {
            if (c == InputDeviceChange.Added) EnableSensors();
        }

        static void EnableSensors()
        {
            if (AttitudeSensor.current != null && !AttitudeSensor.current.enabled)
                InputSystem.EnableDevice(AttitudeSensor.current);
        }

        public void Recenter() { yawOffset = lastRaw.eulerAngles.y; hasSmoothed = false; }

        void LateUpdate()
        {
            if (head == null) return;
            var s = SettingsManager.Current;
            head.localPosition = new Vector3(0f, eyeHeight, 0f);
            if (input != null && input.RecenterPressed) Recenter();

            Quaternion raw;
            bool xr = false;
            var hmd = InputSystem.GetDevice<XRHMD>();

            if (hmd != null && hmd.added)
            {
                raw = hmd.centerEyeRotation.ReadValue();
                xr = true;
            }
            else if (s.gyroEnabled && AttitudeSensor.current != null)
            {
                // Standard gyro -> Unity conversion for landscape. Calibrate on a real device if axes feel off.
                var q = AttitudeSensor.current.attitude.ReadValue();
                raw = Quaternion.Euler(90f, 0f, 0f) * new Quaternion(-q.x, -q.y, q.z, q.w);
            }
            else if (Application.isEditor)
            {
                var m = Mouse.current;
                if (m != null && m.rightButton.isPressed)
                {
                    Vector2 d = m.delta.ReadValue() * 0.1f;
                    editorYaw += d.x;
                    editorPitch = Mathf.Clamp(editorPitch - d.y, -85f, 85f);
                }
                raw = Quaternion.Euler(editorPitch, editorYaw, 0f);
            }
            else return;

            lastRaw = raw;
            Quaternion target = Quaternion.Euler(0f, -yawOffset, 0f) * raw;

            if (xr) { head.localRotation = target; return; }

            if (!hasSmoothed) { smoothed = target; hasSmoothed = true; }
            else
            {
                float t = 1f - Mathf.Pow(Mathf.Clamp(s.gyroSmoothing, 0f, 0.95f), Time.deltaTime * 60f);
                smoothed = Quaternion.Slerp(smoothed, target, t);
            }
            head.localRotation = smoothed;
        }
    }
}
