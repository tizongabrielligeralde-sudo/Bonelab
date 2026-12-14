using UnityEngine;
using UnityEngine.InputSystem;

namespace VRHandGame
{
    /// <summary>
    /// Fake hand tracking for testing in the editor / without a camera pipeline.
    /// Hold F = pinch right hand, H = pinch left hand.
    /// Right hand also auto-pinches periodically when autoAnimate is on.
    /// </summary>
    public class MockHandProvider : MonoBehaviour, IHandTrackingProvider
    {
        public bool autoAnimate = true;
        public bool leftHand = true;
        public float handSize = 0.22f; // wrist->middle MCP, in image-width units

        readonly Vector3[] right = new Vector3[HandLandmark.Count];
        readonly Vector3[] left = new Vector3[HandLandmark.Count];
        float pinchR, pinchL;

        static readonly Vector2[] Mcp = { new Vector2(-0.20f, 0.55f), new Vector2(-0.02f, 0.60f), new Vector2(0.15f, 0.55f), new Vector2(0.30f, 0.45f) };
        static readonly float[][] Seg =
        {
            new[] {0.26f, 0.16f, 0.13f}, new[] {0.30f, 0.18f, 0.14f},
            new[] {0.27f, 0.17f, 0.13f}, new[] {0.21f, 0.12f, 0.11f}
        };

        void Update()
        {
            var kb = Keyboard.current;
            float t = Time.time;
            float tr = (kb != null && kb.fKey.isPressed) ? 1f : (autoAnimate && Mathf.Sin(t * 0.8f) > 0.6f ? 1f : 0f);
            float tl = (kb != null && kb.hKey.isPressed) ? 1f : 0f;
            pinchR = Mathf.MoveTowards(pinchR, tr, Time.deltaTime * 4f);
            pinchL = Mathf.MoveTowards(pinchL, tl, Time.deltaTime * 4f);

            Vector2 sway = new Vector2(Mathf.Sin(t * 0.9f) * 0.02f, Mathf.Sin(t * 1.3f) * 0.015f);
            Fill(right, new Vector2(0.64f, 0.85f) + sway, false, pinchR, 0.12f);
            Fill(left, new Vector2(0.36f, 0.85f) - sway, true, pinchL, 0.12f);
        }

        void Fill(Vector3[] lm, Vector2 wrist, bool mirror, float pinch, float curl)
        {
            float u = handSize / 0.60f;
            float mx = mirror ? -1f : 1f;
            void Put(int i, float x, float up, float z) { lm[i] = new Vector3(wrist.x + mx * x * u, wrist.y - up * u, z * u); }

            Put(0, 0, 0, 0);

            // Thumb
            Vector2 d = new Vector2(-0.55f, 0.83f).normalized;
            Vector2 p = new Vector2(-0.18f, 0.12f);
            Put(1, p.x, p.y, 0f);
            p += d * 0.20f; Put(2, p.x, p.y, -0.03f);
            p += d * 0.20f; Put(3, p.x, p.y, -0.06f);
            p += d * 0.17f; Put(4, p.x, p.y, -0.08f);

            // Four fingers (curl bends them toward the camera)
            for (int f = 0; f < 4; f++)
            {
                float c = curl + (f == 0 ? pinch * 0.5f : 0f);
                Vector2 b = Mcp[f];
                int baseIdx = 5 + f * 4;
                Put(baseIdx, b.x, b.y, 0f);
                float up = b.y, z = 0f;
                for (int j = 0; j < 3; j++)
                {
                    float a = c * (j + 1) * 0.9f;
                    up += Seg[f][j] * Mathf.Cos(a);
                    z -= Seg[f][j] * Mathf.Sin(a);
                    Put(baseIdx + 1 + j, b.x, up, z);
                }
            }

            // Pinch: bring thumb to index fingertip
            Vector3 tip = lm[HandLandmark.IndexTip];
            lm[HandLandmark.ThumbTip] = Vector3.Lerp(lm[HandLandmark.ThumbTip], tip, pinch);
            lm[HandLandmark.ThumbIp] = Vector3.Lerp(lm[HandLandmark.ThumbIp], tip, pinch * 0.55f);
        }

        public bool TryGetHand(Handedness hand, out HandFrame frame)
        {
            if (hand == Handedness.Left && !leftHand) { frame = default; return false; }
            frame = new HandFrame
            {
                Landmarks = hand == Handedness.Right ? right : left,
                Confidence = 1f,
                ImageAspect = 16f / 9f
            };
            return true;
        }
    }
}
