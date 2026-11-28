using UnityEngine;
using Citygame.World;
using Citygame.Game;

namespace Citygame.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 4.2f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 6.5f;
        [SerializeField, Min(0.1f)] private float turnSharpness = 12f;
        [SerializeField, Min(0.1f)] private float acceleration = 18f;
        [SerializeField, Min(0.1f)] private float deceleration = 24f;
        [SerializeField, Range(0f, 1f)] private float airControl = 0.35f;
        [SerializeField] private float jumpHeight = 1.15f;
        [SerializeField] private float gravity = -22f;

        [Header("Camera")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private float verticalVelocity;
        private Vector3 horizontalVelocity;
        private Vector2 mobileInput;
        private bool mobileJumpRequested;
        private bool mobileSprintRequested;
        private ProceduralCitizenVisual citizenVisual;
        private CitygameCharacterAnimationDriver importedAnimation;
        private MissionAbilityController missionAbilities;
        private Vector3 dashVelocity;
        private float dashEnds;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            citizenVisual = GetComponentInChildren<ProceduralCitizenVisual>();
            importedAnimation = GetComponentInChildren<CitygameCharacterAnimationDriver>();
            missionAbilities = GetComponent<MissionAbilityController>();
            if (missionAbilities != null) missionAbilities.AbilityActivated += OnMissionAbilityActivated;
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector2 input = mobileInput.sqrMagnitude > 0.001f ? mobileInput : keyboard;
            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
            forward = Vector3.ProjectOnPlane(forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(right, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            if (right.sqrMagnitude < 0.001f) right = Vector3.right;

            Vector3 moveDirection = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
            bool sprint = mobileSprintRequested || Input.GetKey(KeyCode.LeftShift);
            float targetSpeed = sprint ? sprintSpeed : walkSpeed;
            if (missionAbilities != null && missionAbilities.IsActive(MissionAbility.SuperSpeed)) targetSpeed *= 1.65f;
            Vector3 targetVelocity = moveDirection * targetSpeed;
            float rate = input.sqrMagnitude > 0.001f ? acceleration : deceleration;
            if (!controller.isGrounded) rate *= airControl;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.deltaTime);

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSharpness * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            if (controller.isGrounded && (Input.GetButtonDown("Jump") || mobileJumpRequested))
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            mobileJumpRequested = false;

            verticalVelocity += gravity * Time.deltaTime;
            Vector3 dash = Time.time < dashEnds ? dashVelocity : Vector3.zero;
            controller.Move((horizontalVelocity + dash + Vector3.up * verticalVelocity) * Time.deltaTime);
            if (Time.time >= dashEnds) dashVelocity = Vector3.zero;
            bool moving = horizontalVelocity.sqrMagnitude > 0.08f;
            if (citizenVisual == null) citizenVisual = GetComponentInChildren<ProceduralCitizenVisual>(true);
            if (importedAnimation == null)
                importedAnimation = GetComponentInChildren<CitygameCharacterAnimationDriver>(true);
            if (citizenVisual != null) citizenVisual.SetLocomotion(moving);
            if (importedAnimation != null)
                importedAnimation.SetLocomotion(moving, horizontalVelocity.magnitude / Mathf.Max(0.1f, sprintSpeed));
        }

        private void OnMissionAbilityActivated(MissionAbility ability)
        {
            if (ability != MissionAbility.LightningDash) return;
            Vector3 direction = horizontalVelocity.sqrMagnitude > 0.1f ? horizontalVelocity.normalized : transform.forward;
            dashVelocity = direction * 11f;
            dashEnds = Time.time + 0.28f;
        }

        private void OnDestroy()
        {
            if (missionAbilities != null) missionAbilities.AbilityActivated -= OnMissionAbilityActivated;
        }

        public void SetMobileInput(Vector2 value) { mobileInput = Vector2.ClampMagnitude(value, 1f); }
        public void MobileJump() { mobileJumpRequested = true; }
        public void SetMobileSprint(bool value) { mobileSprintRequested = value; }

        public void SetRiding(bool riding)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            controller.enabled = !riding;
            enabled = !riding;
            if (riding) horizontalVelocity = Vector3.zero;
        }

        public void SetCamera(Transform cameraTarget) { cameraTransform = cameraTarget; }
    }
}
