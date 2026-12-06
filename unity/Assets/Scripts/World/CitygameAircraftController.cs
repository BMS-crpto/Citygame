using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Arcade flight dynamics for the Citygame aircraft. This is a game controller,
    /// not a real-world flight model or pilot-training system.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CitygameAircraftController : MonoBehaviour
    {
        [Header("Propulsion")]
        [SerializeField, Min(0f)] private float maximumThrust = 42000f;
        [SerializeField, Range(0f, 1f)] private float throttleResponse = 0.45f;
        [SerializeField, Min(1f)] private float maximumSpeed = 115f;
        [Header("Aerodynamics")]
        [SerializeField, Min(0f)] private float liftCoefficient = 1.15f;
        [SerializeField, Min(0f)] private float dragCoefficient = 0.018f;
        [SerializeField, Min(0f)] private float controlAuthority = 9500f;
        [SerializeField, Min(0f)] private float stabilityAssist = 2.2f;

        private Rigidbody body;
        private Vector3 flightInput;
        private float throttle;
        private float targetThrottle;

        public float AirspeedKph => body != null ? body.linearVelocity.magnitude * 3.6f : 0f;
        public float Throttle => throttle;

        public void SetFlightInput(Vector3 input) => flightInput = Vector3.ClampMagnitude(input, 1f);
        public void SetThrottle(float value) => targetThrottle = Mathf.Clamp01(value);

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = false;
            body.useGravity = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.maxAngularVelocity = 2.8f;
            body.centerOfMass += new Vector3(0f, -0.12f, 0f);
        }

        private void Update()
        {
            // Keyboard fallback; touch/joystick controls call the public setters.
            if (Mathf.Abs(flightInput.x) < 0.001f && Mathf.Abs(flightInput.y) < 0.001f)
                flightInput = new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), Input.GetAxisRaw("Yaw"));
            if (Input.GetKey(KeyCode.LeftShift)) targetThrottle = 1f;
            if (Input.GetKey(KeyCode.LeftControl)) targetThrottle = 0.35f;
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            throttle = Mathf.MoveTowards(throttle, targetThrottle, throttleResponse * Time.fixedDeltaTime);
            Vector3 velocity = body.linearVelocity;
            float speed = velocity.magnitude;
            float speedFactor = Mathf.Clamp01(speed / maximumSpeed);

            body.AddForce(transform.forward * (maximumThrust * throttle), ForceMode.Force);

            // Lift grows with airspeed and fades naturally when the aircraft slows.
            float lift = speed * speed * liftCoefficient;
            float angleOfAttack = Vector3.Dot(transform.forward, Vector3.up);
            float liftScale = Mathf.Clamp(1f + angleOfAttack * 1.4f, 0.15f, 1.65f);
            body.AddForce(transform.up * (lift * liftScale), ForceMode.Force);

            if (speed > 0.1f)
                body.AddForce(-velocity.normalized * (dragCoefficient * speed * speed), ForceMode.Force);

            // Pitch, roll and yaw are game control torques, blended by airspeed.
            float authority = Mathf.Lerp(0.22f, 1f, speedFactor);
            Vector3 torque = new Vector3(
                -flightInput.y * controlAuthority,
                flightInput.z * controlAuthority * 0.45f,
                -flightInput.x * controlAuthority
            ) * authority;
            body.AddRelativeTorque(torque, ForceMode.Force);

            // Mild angular damping helps mobile players control the aircraft.
            body.AddTorque(-body.angularVelocity * stabilityAssist, ForceMode.Force);
            if (speed > maximumSpeed)
                body.AddForce(-velocity.normalized * ((speed - maximumSpeed) * 180f), ForceMode.Force);
        }

        private void OnDisable()
        {
            flightInput = Vector3.zero;
            targetThrottle = 0f;
        }
    }
}
