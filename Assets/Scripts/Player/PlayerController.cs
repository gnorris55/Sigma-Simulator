using UnityEngine;
using UnityEngine.InputSystem;

namespace SigmaSimulator
{
    /// <summary>
    /// First-person walk and run for the main character.
    /// Speeds come from the design doc: 3 m/s walking, 6 m/s running (hold Sprint).
    /// The player is kept inside the 160 x 100 m town; the Town Map's boundary walls back this up.
    /// Uses the project-wide Input System actions: Player/Move, Player/Look, Player/Sprint.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement (design doc: 3 m/s walk, 6 m/s run)")]
        [SerializeField] float walkSpeed = 3f;
        [SerializeField] float runSpeed = 6f;
        [SerializeField] float gravity = -20f;

        [Header("Look")]
        [SerializeField] Transform cameraPivot;
        [Tooltip("Degrees of turn per pixel of mouse movement.")]
        [SerializeField] float mouseSensitivity = 0.1f;
        [Tooltip("Degrees per second at full stick deflection.")]
        [SerializeField] float stickSensitivity = 180f;
        [SerializeField] float maxPitch = 85f;

        [Header("Town bounds (design doc: 160 x 100 m, centred on the origin)")]
        [SerializeField] Vector2 townSize = new Vector2(160f, 100f);

        CharacterController controller;
        InputAction moveAction, lookAction, sprintAction;
        float pitch;
        float verticalVelocity;
        bool inputEnabled = true;

        /// <summary>While true the player can look around but not walk (e.g. mid bench press). Gravity still applies.</summary>
        public bool MovementLocked { get; set; }

        public float WalkSpeed => walkSpeed;
        public bool InputEnabled => inputEnabled;
        public float RunSpeed => runSpeed;
        public Vector2 TownSize => townSize;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            var actions = InputSystem.actions;
            if (actions != null)
            {
                moveAction = actions.FindAction("Player/Move");
                lookAction = actions.FindAction("Player/Look");
                sprintAction = actions.FindAction("Player/Sprint");
            }
            if (cameraPivot != null) pitch = NormalizeAngle(cameraPivot.localEulerAngles.x);
        }

        void OnEnable()
        {
            moveAction?.Enable();
            lookAction?.Enable();
            sprintAction?.Enable();
            SetCursorLocked(inputEnabled);
        }

        void OnDisable() => SetCursorLocked(false);

        /// <summary>Turn the player's controls off (e.g. while paused): no moving or looking, and the mouse is freed.</summary>
        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            SetCursorLocked(enabled);
        }

        void Update()
        {
            if (!inputEnabled) return;

            // If the mouse got freed (e.g. the window lost focus), clicking the game view captures it again.
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !PointerOverUI()) SetCursorLocked(true);

            if (lookAction != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = lookAction.ReadValue<Vector2>();
                bool fromStick = lookAction.activeControl?.device is Gamepad;
                Look(fromStick ? look * (stickSensitivity * Time.deltaTime) : look * mouseSensitivity);
            }

            Vector2 move = moveAction != null && !MovementLocked ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            bool sprint = sprintAction != null && sprintAction.IsPressed();
            Step(move, sprint, Time.deltaTime);
        }

        /// <summary>Turn by the given degrees: x = yaw (body), y = pitch (camera).</summary>
        public void Look(Vector2 degrees)
        {
            transform.Rotate(0f, degrees.x, 0f);
            pitch = Mathf.Clamp(pitch - degrees.y, -maxPitch, maxPitch);
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        /// <summary>Move one frame. move: x = strafe, y = forward, each -1..1.</summary>
        public void Step(Vector2 move, bool sprint, float deltaTime)
        {
            move = Vector2.ClampMagnitude(move, 1f);
            float speed = sprint ? runSpeed : walkSpeed;
            Vector3 horizontal = (transform.right * move.x + transform.forward * move.y) * speed;

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * deltaTime;

            Vector3 delta = (horizontal + Vector3.up * verticalVelocity) * deltaTime;

            // Stay inside the town.
            Vector3 position = transform.position;
            float halfX = townSize.x * 0.5f - controller.radius;
            float halfZ = townSize.y * 0.5f - controller.radius;
            delta.x = Mathf.Clamp(position.x + delta.x, -halfX, halfX) - position.x;
            delta.z = Mathf.Clamp(position.z + delta.z, -halfZ, halfZ) - position.z;

            controller.Move(delta);
        }

        /// <summary>Move instantly, e.g. when loading a save.</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            controller.enabled = true;
            verticalVelocity = 0f;
        }

        // Clicking a HUD button (with the mouse freed by Esc) shouldn't capture the mouse again.
        static bool PointerOverUI() =>
            UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        static float NormalizeAngle(float degrees) => degrees > 180f ? degrees - 360f : degrees;
    }
}
