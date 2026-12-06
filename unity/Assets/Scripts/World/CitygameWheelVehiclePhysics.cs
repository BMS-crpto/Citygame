using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Rigidbody + WheelCollider vehicle dynamics for drivable road vehicles.
    /// Assign four WheelColliders and their visual wheel transforms in the prefab.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CitygameWheelVehiclePhysics : MonoBehaviour
    {
        [System.Serializable]
        private sealed class Wheel
        {
            public WheelCollider collider;
            public Transform visual;
            public bool steer;
            public bool drive = true;
            public bool handbrake;
        }

        [SerializeField] private Wheel[] wheels = new Wheel[4];
        [Header("Powertrain")]
        [SerializeField, Min(0f)] private float motorTorque = 1850f;
        [SerializeField, Min(0f)] private float serviceBrakeTorque = 3200f;
        [SerializeField, Min(0f)] private float handbrakeTorque = 5200f;
        [SerializeField, Min(1f)] private float maxSpeedKph = 220f;
        [SerializeField, Range(5f, 45f)] private float steeringAngle = 32f;
        [SerializeField, Range(0f, 1f)] private float steeringAtMaxSpeed = 0.32f;
        [Header("Chassis")]
        [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0.05f);
        [SerializeField, Min(0f)] private float downforce = 28f;
        [SerializeField, Min(0f)] private float antiRollForce = 6500f;
        [SerializeField, Min(0f)] private float coastBrakeTorque = 90f;

        private Rigidbody body;
        private Vector2 driveInput;
        private bool handbrakeInput;
        private float speedKph;

        public float SpeedKph => speedKph;

        public void ConfigureWheelSet(WheelCollider[] colliders, Transform[] visuals)
        {
            if (colliders == null || visuals == null || colliders.Length != 4 || visuals.Length != 4)
                throw new System.ArgumentException("A road vehicle requires four matching wheel colliders and visual meshes.");

            wheels = new Wheel[4];
            for (int i = 0; i < 4; i++)
            {
                if (colliders[i] == null)
                    throw new System.ArgumentException("WheelCollider entry " + i + " is missing.");
                wheels[i] = new Wheel
                {
                    collider = colliders[i],
                    visual = visuals[i],
                    steer = i == 1 || i == 3,
                    drive = true,
                    handbrake = i == 0 || i == 2
                };
            }
        }

        public void SetDriveInput(Vector2 input) => driveInput = Vector2.ClampMagnitude(input, 1f);
        public void SetHandbrake(bool active) => handbrakeInput = active;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = false;
            body.useGravity = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.centerOfMass += centerOfMassOffset;
            body.maxAngularVelocity = 7f;

            if (wheels != null && wheels.Length > 0)
                foreach (Wheel wheel in wheels)
                    if (wheel != null && wheel.collider == null)
                        Debug.LogWarning("Citygame vehicle has a WheelCollider entry awaiting prefab configuration.", this);
        }

        private void Update()
        {
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (driveInput.sqrMagnitude < 0.0001f)
                driveInput = Vector2.ClampMagnitude(keyboard, 1f);

            if (Input.GetKeyDown(KeyCode.Space)) handbrakeInput = true;
            if (Input.GetKeyUp(KeyCode.Space)) handbrakeInput = false;
        }

        private void FixedUpdate()
        {
            if (wheels == null || wheels.Length != 4 || body == null) return;
            for (int i = 0; i < wheels.Length; i++)
                if (wheels[i] == null || wheels[i].collider == null) return;

            speedKph = body.linearVelocity.magnitude * 3.6f;
            float speedFactor = Mathf.Clamp01(speedKph / maxSpeedKph);
            float steerLimit = steeringAngle * Mathf.Lerp(1f, steeringAtMaxSpeed, speedFactor);
            float forwardSpeed = Vector3.Dot(body.linearVelocity, transform.forward);
            bool reversingAgainstMotion = Mathf.Abs(forwardSpeed) > 1f &&
                                          Mathf.Sign(driveInput.y) != Mathf.Sign(forwardSpeed);
            bool braking = reversingAgainstMotion || Mathf.Abs(driveInput.y) < 0.025f;

            foreach (Wheel wheel in wheels)
            {
                if (wheel == null || wheel.collider == null) continue;
                WheelCollider wc = wheel.collider;
                wc.steerAngle = wheel.steer ? driveInput.x * steerLimit : 0f;
                wc.motorTorque = wheel.drive && !braking && speedKph < maxSpeedKph
                    ? driveInput.y * motorTorque * (1f - speedFactor * 0.55f)
                    : 0f;

                float brake = reversingAgainstMotion
                    ? serviceBrakeTorque * Mathf.Abs(driveInput.y)
                    : (Mathf.Abs(driveInput.y) < 0.025f ? coastBrakeTorque : 0f);
                if (handbrakeInput && wheel.handbrake)
                    brake = Mathf.Max(brake, handbrakeTorque);
                wc.brakeTorque = brake;
            }

            ApplyAntiRoll(wheels[0], wheels[1]);
            ApplyAntiRoll(wheels[2], wheels[3]);
            body.AddForce(-transform.up * (downforce * body.linearVelocity.magnitude), ForceMode.Force);
        }

        private void ApplyAntiRoll(Wheel left, Wheel right)
        {
            if (left == null || right == null || left.collider == null || right.collider == null) return;
            bool groundedLeft = left.collider.GetGroundHit(out WheelHit hitLeft);
            bool groundedRight = right.collider.GetGroundHit(out WheelHit hitRight);
            float travelLeft = groundedLeft
                ? (-left.collider.transform.InverseTransformPoint(hitLeft.point).y - left.collider.radius) / left.collider.suspensionDistance
                : 1f;
            float travelRight = groundedRight
                ? (-right.collider.transform.InverseTransformPoint(hitRight.point).y - right.collider.radius) / right.collider.suspensionDistance
                : 1f;
            float force = (travelLeft - travelRight) * antiRollForce;
            if (groundedLeft) body.AddForceAtPosition(left.collider.transform.up * -force, left.collider.transform.position);
            if (groundedRight) body.AddForceAtPosition(right.collider.transform.up * force, right.collider.transform.position);
        }

        private void LateUpdate()
        {
            if (wheels == null) return;
            foreach (Wheel wheel in wheels)
            {
                if (wheel == null || wheel.collider == null || wheel.visual == null) continue;
                wheel.collider.GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheel.visual.SetPositionAndRotation(position, rotation * Quaternion.Euler(0f, 0f, 90f));
            }
        }

        private void OnDisable()
        {
            driveInput = Vector2.zero;
            handbrakeInput = false;
        }
    }
}
