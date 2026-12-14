using UnityEngine;

namespace VRHandGame
{
    /// <summary>
    /// Builds a complete test scene at runtime (rig, hands, menu, floor, grabbable props),
    /// so the project works from an empty scene. Replace with a real scene/prefabs as the game grows.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            if (FindFirstObjectByType<GameBootstrap>() == null)
                new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
        }

        void Start()
        {
            BuildEnvironment();
            BuildRig();
        }

        // ------------------------------------------------------------ rig
        void BuildRig()
        {
            var oldCam = Camera.main;
            if (oldCam != null) Destroy(oldCam.gameObject);

            var rig = new GameObject("PlayerRig");
            rig.transform.position = new Vector3(0f, 0.05f, -2f);
            var cc = rig.AddComponent<CharacterController>();
            cc.height = 1.7f; cc.radius = 0.3f; cc.center = new Vector3(0f, 0.85f, 0f);
            cc.stepOffset = 0.3f; cc.skinWidth = 0.03f;

            var headGo = new GameObject("Head") { tag = "MainCamera" };
            headGo.transform.SetParent(rig.transform, false);
            var cam = headGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f; cam.farClipPlane = 200f;
            headGo.AddComponent<AudioListener>();

            var input = rig.AddComponent<GamepadInput>();

            var tracker = rig.AddComponent<HeadTracker>();
            tracker.head = headGo.transform; tracker.input = input;

            var loco = rig.AddComponent<PlayerLocomotion>();
            loco.head = headGo.transform; loco.input = input;

            headGo.AddComponent<ComfortVignette>().locomotion = loco;
            rig.AddComponent<StereoVRController>();

            // Hand tracking providers
            rig.AddComponent<MediaPipeHandProvider>();
            if (Application.isEditor) rig.AddComponent<MockHandProvider>();
            var hands = rig.AddComponent<HandTrackingManager>();
            hands.head = headGo.transform; hands.input = input;

            var gaze = rig.AddComponent<GazeGrabber>();
            gaze.input = input; gaze.head = headGo.transform; gaze.hands = hands;

            var menu = rig.AddComponent<SettingsMenu>();
            menu.head = headGo.transform; menu.input = input; menu.headTracker = tracker;
        }

        // ------------------------------------------------------------ world
        void BuildEnvironment()
        {
            if (FindFirstObjectByType<Light>() == null)
            {
                var l = new GameObject("Sun").AddComponent<Light>();
                l.type = LightType.Directional;
                l.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }

            var floorCol = new Color(0.25f, 0.28f, 0.32f);
            Prim(PrimitiveType.Cube, "Floor", new Vector3(0, -0.5f, 0), new Vector3(60, 1, 60), floorCol);
            var wallCol = new Color(0.18f, 0.2f, 0.25f);
            Prim(PrimitiveType.Cube, "WallN", new Vector3(0, 2, 30), new Vector3(60, 4, 1), wallCol);
            Prim(PrimitiveType.Cube, "WallS", new Vector3(0, 2, -30), new Vector3(60, 4, 1), wallCol);
            Prim(PrimitiveType.Cube, "WallE", new Vector3(30, 2, 0), new Vector3(1, 4, 60), wallCol);
            Prim(PrimitiveType.Cube, "WallW", new Vector3(-30, 2, 0), new Vector3(1, 4, 60), wallCol);

            // Steps
            for (int i = 0; i < 6; i++)
                Prim(PrimitiveType.Cube, "Step" + i, new Vector3(6, 0.1f * (i + 1), 4 + i * 0.6f), new Vector3(3, 0.2f * (i + 1), 0.6f), new Color(0.4f, 0.4f, 0.5f));

            // Table with grabbable props
            Prim(PrimitiveType.Cube, "Table", new Vector3(0, 0.4f, 1.5f), new Vector3(2.0f, 0.8f, 0.9f), new Color(0.45f, 0.32f, 0.2f));
            Prop(PrimitiveType.Cube, new Vector3(-0.7f, 1.0f, 1.5f), Vector3.one * 0.15f, Color.red);
            Prop(PrimitiveType.Sphere, new Vector3(-0.25f, 1.0f, 1.5f), Vector3.one * 0.14f, Color.green);
            Prop(PrimitiveType.Cylinder, new Vector3(0.2f, 1.0f, 1.5f), new Vector3(0.12f, 0.12f, 0.12f), Color.yellow);
            Prop(PrimitiveType.Capsule, new Vector3(0.65f, 1.0f, 1.5f), new Vector3(0.1f, 0.12f, 0.1f), Color.cyan);

            // Box pyramid
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 4 - row; i++)
                    Prop(PrimitiveType.Cube, new Vector3(-4f + i * 0.45f + row * 0.225f, 0.1f + row * 0.2f, 3f), Vector3.one * 0.2f,
                         Color.HSVToRGB((row * 0.17f + i * 0.05f) % 1f, 0.6f, 0.9f));

            // Loose balls
            for (int i = 0; i < 5; i++)
                Prop(PrimitiveType.Sphere, new Vector3(2f + i * 0.35f, 0.3f, 2.2f), Vector3.one * 0.2f, Color.HSVToRGB(i * 0.18f, 0.7f, 0.95f));
        }

        static GameObject Prim(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = color;
            return go;
        }

        static void Prop(PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var go = Prim(type, "Prop_" + type, pos, scale, color);
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = Mathf.Max(0.2f, scale.x * scale.y * scale.z * 400f);
            go.AddComponent<Grabbable>();
        }
    }
}
