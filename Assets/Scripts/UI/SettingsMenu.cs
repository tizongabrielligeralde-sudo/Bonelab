using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace VRHandGame
{
    /// <summary>
    /// World-space settings menu with 4 tabs (Movement, Controls, Hands, Display).
    /// Open with Start / Menu (Tab on keyboard). Navigate with D-pad or left stick, confirm with South,
    /// change sliders with left/right, close with East (B / Circle) or Menu.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }

        public Transform head;
        public GamepadInput input;
        public HeadTracker headTracker;

        GameObject canvasGO;
        readonly List<GameObject> pages = new List<GameObject>();
        static GameSettings S => SettingsManager.Current;

        static readonly GamepadButton[] ButtonValues =
        {
            GamepadButton.South, GamepadButton.East, GamepadButton.West, GamepadButton.North,
            GamepadButton.LeftShoulder, GamepadButton.RightShoulder,
            GamepadButton.LeftTrigger, GamepadButton.RightTrigger,
            GamepadButton.LeftStick, GamepadButton.RightStick
        };
        static readonly string[] ButtonNames =
        {
            "South (A / Cross)", "East (B / Circle)", "West (X / Square)", "North (Y / Triangle)",
            "L1 / L", "R1 / R", "L2 / ZL", "R2 / ZR", "L3", "R3"
        };
        static readonly int[] FpsValues = { 30, 60, 72, 90, 120 };
        static readonly string[] OffOn = { "Off", "On" };

        void Start()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }
            Build();
            canvasGO.SetActive(false);
        }

        void Update()
        {
            if (input.MenuPressed) { if (IsOpen) Close(); else Open(); }
            else if (IsOpen && input.BackPressed) Close();
        }

        public void Open()
        {
            IsOpen = true;
            canvasGO.SetActive(true);
            Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
            Vector3 pos = head.position + fwd.normalized * 1.4f;
            canvasGO.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(pos - head.position));
            ShowPage(0);
        }

        public void Close()
        {
            IsOpen = false;
            canvasGO.SetActive(false);
            SettingsManager.Save();
        }

        // ---------------------------------------------------------------- build
        void Build()
        {
            if (canvasGO != null) Destroy(canvasGO);
            pages.Clear();

            canvasGO = new GameObject("SettingsCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = head.GetComponent<Camera>();
            canvasGO.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;
            canvasGO.AddComponent<GraphicRaycaster>();
            var rt = canvasGO.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(800, 900);
            rt.localScale = Vector3.one * 0.0011f;

            var bg = UIFactory.MakeImage(canvasGO.transform, UIFactory.Panel, "Background");
            UIFactory.Stretch(bg.rectTransform);

            var title = UIFactory.MakeText(bg.transform, "SETTINGS", 40, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, 0, 1, 1, 1, 0, -70, 0, 0);

            // Tabs
            var tabRow = UIFactory.NewRect("Tabs", bg.transform);
            Anchor(tabRow, 0, 1, 1, 1, 20, -145, -20, -75);
            var tabLayout = tabRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            tabLayout.spacing = 8; tabLayout.childControlWidth = tabLayout.childControlHeight = true;
            tabLayout.childForceExpandWidth = tabLayout.childForceExpandHeight = true;
            string[] tabNames = { "Movement", "Controls", "Hands", "Display" };

            // Pages
            var pageArea = UIFactory.NewRect("Pages", bg.transform);
            UIFactory.Stretch(pageArea, 20, 100, 20, 155);
            for (int i = 0; i < tabNames.Length; i++)
            {
                int idx = i;
                UIFactory.MakeButton(tabRow, tabNames[i], () => ShowPage(idx), out _, 26);
                pages.Add(MakePage(pageArea, tabNames[i]).gameObject);
            }
            FillMovement(pages[0].transform);
            FillControls(pages[1].transform);
            FillHands(pages[2].transform);
            FillDisplay(pages[3].transform);

            // Bottom bar
            var bar = UIFactory.NewRect("Bottom", bg.transform);
            Anchor(bar, 0, 0, 1, 0, 20, 15, -20, 90);
            var hl = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 12; hl.childControlWidth = hl.childControlHeight = true;
            hl.childForceExpandWidth = hl.childForceExpandHeight = true;
            UIFactory.MakeButton(bar, "Reset Defaults", () => { SettingsManager.ResetToDefaults(); Rebuild(); }, out _);
            UIFactory.MakeButton(bar, "Save & Close", Close, out _);
        }

        void Rebuild()
        {
            bool open = IsOpen;
            Vector3 p = canvasGO.transform.position; Quaternion r = canvasGO.transform.rotation;
            Build();
            canvasGO.transform.SetPositionAndRotation(p, r);
            canvasGO.SetActive(open);
            if (open) ShowPage(0);
        }

        static void Anchor(RectTransform rt, float ax0, float ay0, float ax1, float ay1, float l, float b, float r, float t)
        {
            rt.anchorMin = new Vector2(ax0, ay0); rt.anchorMax = new Vector2(ax1, ay1);
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(r, t);
        }

        RectTransform MakePage(Transform parent, string name)
        {
            var rt = UIFactory.NewRect(name, parent);
            UIFactory.Stretch(rt);
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 10; v.padding = new RectOffset(10, 10, 10, 10);
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return rt;
        }

        void ShowPage(int index)
        {
            for (int i = 0; i < pages.Count; i++) pages[i].SetActive(i == index);
            var first = pages[index].GetComponentInChildren<Selectable>();
            if (first != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(first.gameObject);
        }

        // ---------------------------------------------------------------- pages
        void FillMovement(Transform p)
        {
            AddSlider(p, "Move speed", 0.5f, 6f, false, () => S.moveSpeed, v => S.moveSpeed = v, "0.0");
            AddCycle(p, "Turn mode", new[] { "Snap", "Smooth" }, () => (int)S.turnMode, v => S.turnMode = (TurnMode)v);
            AddSlider(p, "Snap angle", 15f, 90f, true, () => S.snapAngle, v => S.snapAngle = v, "0");
            AddSlider(p, "Smooth turn speed", 30f, 240f, true, () => S.smoothTurnSpeed, v => S.smoothTurnSpeed = v, "0");
            AddCycle(p, "Comfort vignette", OffOn, () => S.comfortVignette ? 1 : 0, v => S.comfortVignette = v == 1);
            AddSlider(p, "Vignette strength", 0f, 1f, false, () => S.vignetteStrength, v => S.vignetteStrength = v, "0.00");
        }

        void FillControls(Transform p)
        {
            AddSlider(p, "Stick deadzone", 0f, 0.5f, false, () => S.stickDeadzone, v => S.stickDeadzone = v, "0.00");
            AddSlider(p, "Stick sensitivity", 0.5f, 2f, false, () => S.stickSensitivity, v => S.stickSensitivity = v, "0.00");
            AddCycle(p, "Jump button", ButtonNames, () => Array.IndexOf(ButtonValues, S.jumpButton), v => S.jumpButton = ButtonValues[v]);
            AddCycle(p, "Grab button", ButtonNames, () => Array.IndexOf(ButtonValues, S.grabButton), v => S.grabButton = ButtonValues[v]);
            AddCycle(p, "Dominant hand", new[] { "Left", "Right" }, () => S.rightHandDominant ? 1 : 0, v => S.rightHandDominant = v == 1);
            AddCycle(p, "Gyro head tracking", OffOn, () => S.gyroEnabled ? 1 : 0, v => S.gyroEnabled = v == 1);
            AddSlider(p, "Gyro smoothing", 0f, 0.9f, false, () => S.gyroSmoothing, v => S.gyroSmoothing = v, "0.00");
        }

        void FillHands(Transform p)
        {
            AddCycle(p, "Hand tracking", OffOn, () => S.handTrackingEnabled ? 1 : 0, v => S.handTrackingEnabled = v == 1);
            AddCycle(p, "Show hands", OffOn, () => S.showHands ? 1 : 0, v => S.showHands = v == 1);
            AddSlider(p, "Hand smoothing", 0f, 0.9f, false, () => S.handSmoothing, v => S.handSmoothing = v, "0.00");
            AddSlider(p, "Pinch threshold", 0.15f, 0.6f, false, () => S.pinchThreshold, v => S.pinchThreshold = v, "0.00");
            AddSlider(p, "Hand scale", 0.5f, 2f, false, () => S.handScale, v => S.handScale = v, "0.00");
        }

        void FillDisplay(Transform p)
        {
            AddCycle(p, "Stereo VR", OffOn, () => S.stereoVR ? 1 : 0, v => S.stereoVR = v == 1);
            AddSlider(p, "Render scale", 0.5f, 1.2f, false, () => S.renderScale, v => S.renderScale = v, "0.00");
            AddCycle(p, "Graphics quality", QualitySettings.names, () => S.qualityLevel, v => S.qualityLevel = v);
            var fps = new string[FpsValues.Length];
            for (int i = 0; i < fps.Length; i++) fps[i] = FpsValues[i] + " FPS";
            AddCycle(p, "Target FPS", fps, () => Mathf.Max(0, Array.IndexOf(FpsValues, S.targetFps)), v => S.targetFps = FpsValues[v]);
            var rc = UIFactory.MakeButton(Row(p, 64).transform, "Recenter view", () => { if (headTracker != null) headTracker.Recenter(); }, out _);
            UIFactory.Stretch(rc.GetComponent<RectTransform>());
        }

        // ---------------------------------------------------------------- row helpers
        static GameObject Row(Transform parent, float height)
        {
            var rt = UIFactory.NewRect("Row", parent);
            rt.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            return rt.gameObject;
        }

        void AddSlider(Transform page, string label, float min, float max, bool whole,
                       Func<float> get, Action<float> set, string fmt)
        {
            var row = Row(page, 64);
            var h = row.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 12; h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = true;

            var l = UIFactory.MakeText(row.transform, label, 27, TextAnchor.MiddleLeft);
            l.gameObject.AddComponent<LayoutElement>().preferredWidth = 290;

            var sl = UIFactory.MakeSlider(row.transform);
            var le = sl.gameObject.AddComponent<LayoutElement>(); le.preferredWidth = 300; le.flexibleWidth = 1;

            var v = UIFactory.MakeText(row.transform, "", 26, TextAnchor.MiddleRight);
            v.gameObject.AddComponent<LayoutElement>().preferredWidth = 80;

            sl.minValue = min; sl.maxValue = max; sl.wholeNumbers = whole;
            sl.SetValueWithoutNotify(Mathf.Clamp(get(), min, max));
            v.text = sl.value.ToString(fmt);
            sl.onValueChanged.AddListener(x => { set(x); v.text = x.ToString(fmt); SettingsManager.NotifyChanged(); });
        }

        void AddCycle(Transform page, string label, string[] options, Func<int> get, Action<int> set)
        {
            var row = Row(page, 64);
            Text text = null;
            Action refresh = () => text.text = label + ":  " + options[Mathf.Clamp(get(), 0, options.Length - 1)];
            var btn = UIFactory.MakeButton(row.transform, "", () =>
            {
                set((get() + 1) % options.Length);
                refresh();
                SettingsManager.NotifyChanged();
            }, out text);
            UIFactory.Stretch(btn.GetComponent<RectTransform>());
            refresh();
        }
    }
}
