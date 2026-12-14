using System;
using UnityEngine.InputSystem.LowLevel;

namespace VRHandGame
{
    public enum TurnMode { Snap = 0, Smooth = 1 }

    /// <summary>All user-tweakable settings. Serialized to JSON by SettingsManager.</summary>
    [Serializable]
    public class GameSettings
    {
        public int version = 1;

        // Movement / comfort
        public float moveSpeed = 2.5f;
        public TurnMode turnMode = TurnMode.Snap;
        public float snapAngle = 30f;
        public float smoothTurnSpeed = 90f;
        public bool comfortVignette = true;
        public float vignetteStrength = 0.7f;

        // Controls
        public float stickDeadzone = 0.15f;
        public float stickSensitivity = 1f;
        public GamepadButton jumpButton = GamepadButton.South;
        public GamepadButton grabButton = GamepadButton.RightTrigger;
        public bool rightHandDominant = true;
        public bool gyroEnabled = true;
        public float gyroSmoothing = 0.2f;

        // Hand tracking
        public bool handTrackingEnabled = true;
        public bool showHands = true;
        public float handSmoothing = 0.5f;
        public float pinchThreshold = 0.35f;
        public float handScale = 1f;

        // Display / performance
        public bool stereoVR = true;
        public float renderScale = 1f;
        public int qualityLevel = 1;
        public int targetFps = 60;
    }
}
