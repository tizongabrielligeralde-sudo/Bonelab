using UnityEngine;

namespace VRHandGame
{
    /// <summary>Darkens screen edges while moving/turning to reduce motion sickness. Quad parented to the camera.</summary>
    public class ComfortVignette : MonoBehaviour
    {
        public PlayerLocomotion locomotion;
        Material mat;
        Renderer rend;
        float alpha;

        void Start()
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(quad.GetComponent<Collider>());
            quad.name = "ComfortVignette";
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = new Vector3(0f, 0f, 0.3f);
            quad.transform.localScale = new Vector3(1.1f, 1.1f, 1f);

            mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = BuildTexture() };
            mat.renderQueue = 4000;
            rend = quad.GetComponent<Renderer>();
            rend.sharedMaterial = mat;
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rend.enabled = false;
        }

        void Update()
        {
            var s = SettingsManager.Current;
            float target = 0f;
            if (s.comfortVignette && locomotion != null)
                target = Mathf.Clamp01(locomotion.SpeedNormalized * 0.8f + locomotion.TurnEffect) * s.vignetteStrength;
            alpha = Mathf.Lerp(alpha, target, Time.deltaTime * 6f);
            rend.enabled = alpha > 0.01f;
            mat.color = new Color(0f, 0f, 0f, alpha);
        }

        static Texture2D BuildTexture()
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y) / (n - 1), new Vector2(0.5f, 0.5f)) * 2f;
                    float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 0.95f, r));
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
                }
            tex.Apply();
            return tex;
        }
    }
}
