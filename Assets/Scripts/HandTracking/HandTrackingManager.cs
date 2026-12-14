using System.Collections;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace VRHandGame
{
    /// <summary>Creates both hands, picks a tracking provider (MediaPipe on device, mock in editor) and updates them each frame.</summary>
    public class HandTrackingManager : MonoBehaviour
    {
        public Transform head;
        public GamepadInput input;

        [Header("Camera model (phone back camera)")]
        public float cameraHFovDeg = 65f;
        public float realHandSize = 0.09f;   // metres, wrist -> middle MCP
        public float minDistance = 0.18f;
        public float maxDistance = 0.75f;

        [Header("Grabbing")]
        public float grabRadius = 0.08f;

        [Header("Providers")]
        public bool useMockInEditor = true;

        public TrackedHand LeftHand { get; private set; }
        public TrackedHand RightHand { get; private set; }
        public TrackedHand Dominant => SettingsManager.Current.rightHandDominant ? RightHand : LeftHand;

        IHandTrackingProvider provider;

        void Start()
        {
            LeftHand = CreateHand(Handedness.Left);
            RightHand = CreateHand(Handedness.Right);

            var mock = GetComponent<MockHandProvider>();
            if (Application.isEditor && useMockInEditor && mock != null) provider = mock;
            else provider = GetComponent<MediaPipeHandProvider>();

            RequestCameraPermission();
        }

        TrackedHand CreateHand(Handedness side)
        {
            var go = new GameObject(side + "Hand");
            var model = go.AddComponent<HandModel>();
            model.Build();
            model.SetVisible(false);
            var anchor = new GameObject(side + "GrabAnchor").AddComponent<GrabAnchor>();
            var hand = go.AddComponent<TrackedHand>();
            hand.side = side; hand.model = model; hand.anchor = anchor;
            return hand;
        }

        void Update()
        {
            var s = SettingsManager.Current;
            bool enabled = s.handTrackingEnabled && provider != null && !SettingsMenu.IsOpen;

            Dominant.ExternalGrab = input != null && input.GrabHeld && Dominant.IsTracked && !SettingsMenu.IsOpen;
            var other = Dominant == RightHand ? LeftHand : RightHand;
            other.ExternalGrab = false;

            Tick(LeftHand, enabled, s);
            Tick(RightHand, enabled, s);
        }

        void Tick(TrackedHand h, bool enabled, GameSettings s)
        {
            HandFrame f = default;
            bool has = enabled && provider.TryGetHand(h.side, out f);
            h.Tick(has, f, this, s);
        }

        void RequestCameraPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
                Permission.RequestUserPermission(Permission.Camera);
#elif UNITY_IOS && !UNITY_EDITOR
            StartCoroutine(RequestIOS());
#endif
        }

#if UNITY_IOS
        IEnumerator RequestIOS() { yield return Application.RequestUserAuthorization(UserAuthorization.WebCam); }
#endif
    }
}
