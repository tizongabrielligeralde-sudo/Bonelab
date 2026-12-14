using UnityEngine;

namespace VRHandGame
{
    /// <summary>Stick locomotion relative to where the head is looking, snap/smooth turning, jump, gravity.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour
    {
        public Transform head;
        public GamepadInput input;
        public float gravity = -18f;
        public float jumpHeight = 1f;
        public float sprintMultiplier = 1.6f;

        public float SpeedNormalized { get; private set; }
        public float TurnEffect { get; private set; }

        CharacterController cc;
        float verticalVelocity;
        bool stickLatched;

        void Awake() { cc = GetComponent<CharacterController>(); }

        void Update()
        {
            var s = SettingsManager.Current;
            float dt = Time.deltaTime;
            bool menu = SettingsMenu.IsOpen;

            if (!menu) HandleTurn(s, dt);
            TurnEffect = Mathf.MoveTowards(TurnEffect, 0f, dt * 3f);

            Vector2 move = menu ? Vector2.zero : input.Move;
            Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (fwd.sqrMagnitude < 0.01f) fwd = transform.forward;
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd);
            Vector3 dir = fwd * move.y + right * move.x;

            bool sprint = !menu && input.SprintHeld;
            float speed = s.moveSpeed * (sprint ? sprintMultiplier : 1f);

            if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (!menu && cc.isGrounded && input.JumpPressed) verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);
            verticalVelocity += gravity * dt;

            cc.Move((dir * speed + Vector3.up * verticalVelocity) * dt);
            SpeedNormalized = Mathf.Clamp01(dir.magnitude) * (sprint ? 1.3f : 1f);
        }

        void HandleTurn(GameSettings s, float dt)
        {
            if (s.turnMode == TurnMode.Snap)
            {
                if (input.SnapLeftPressed) Snap(-s.snapAngle);
                if (input.SnapRightPressed) Snap(s.snapAngle);
                float t = input.Turn;
                if (!stickLatched && Mathf.Abs(t) > 0.6f) { Snap(Mathf.Sign(t) * s.snapAngle); stickLatched = true; }
                else if (stickLatched && Mathf.Abs(t) < 0.3f) stickLatched = false;
            }
            else
            {
                float t = Mathf.Clamp(input.Turn + (input.SnapRightHeld ? 1f : 0f) - (input.SnapLeftHeld ? 1f : 0f), -1f, 1f);
                if (Mathf.Abs(t) > 0.001f)
                {
                    transform.RotateAround(head.position, Vector3.up, t * s.smoothTurnSpeed * dt);
                    TurnEffect = Mathf.Max(TurnEffect, Mathf.Abs(t));
                }
            }
        }

        void Snap(float angle)
        {
            transform.RotateAround(head.position, Vector3.up, angle);
            TurnEffect = 0.6f;
        }
    }
}
