using UnityEngine;
using Citygame.Player;

namespace Citygame.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class RideableCar : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float driveSpeed = 14f;
        [SerializeField, Min(1f)] private float turnSpeed = 72f;
        [SerializeField, Min(0.1f)] private float acceleration = 5.5f;
        [SerializeField, Min(0.1f)] private float braking = 11f;
        [SerializeField, Min(0.1f)] private float steeringWheelAngle = 420f;
        [SerializeField] private Transform seatPoint;
        [SerializeField] private Transform exitPoint;
        private ThirdPersonMotor occupant;
        private Rigidbody body;
        private CitygameWheelVehiclePhysics wheelPhysics;
        private FollowCamera followCamera;
        private bool occupied;
        private Vector2 mobileDriveInput;
        private Transform cockpitAnchor;
        private Transform cameraTarget;
        private bool cockpitView;
        private Light[] headlights;
        private bool headlightsOn;
        private Transform steeringWheel;
        private Transform[] wheelVisuals;
        private TextMesh speedDisplay;
        private float currentSpeed;
        private float fuelPercent = 100f;
        private float conditionPercent = 100f;
        private Color originalPaint = Color.white;
        private string currentGear = "N";
        private Transform[] suspensionPivots;
        private readonly RaycastHit[] suspensionHits = new RaycastHit[16];
        private readonly float[] suspensionRest = { -0.18f, -0.18f, -0.18f, -0.18f };
        private float steeringVisual;

        public bool IsOccupied => occupied;
        public bool IsCockpitView => cockpitView;
        public bool HeadlightsOn => headlightsOn;
        public float SpeedKph => Mathf.Abs(currentSpeed) * 3.6f;
        public float FuelPercent => fuelPercent;
        public float ConditionPercent => conditionPercent;
        public string CurrentGear => currentGear;

        public void Repair()
        {
            conditionPercent = 100f;
            Renderer bodyRenderer = GetComponent<Renderer>();
            if (bodyRenderer != null) bodyRenderer.material.color = originalPaint;
        }

        public void Refuel() { fuelPercent = 100f; }

        public void SetPaint(Color color)
        {
            Renderer bodyRenderer = GetComponent<Renderer>();
            originalPaint = color;
            if (bodyRenderer != null) bodyRenderer.material.color = color;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision == null || collision.collider == null) return;
            float impact = Mathf.Max(collision.relativeVelocity.magnitude, Mathf.Abs(currentSpeed));
            if (impact < 5f) return;
            conditionPercent = Mathf.Max(0f, conditionPercent - (impact - 4f) * 2.2f);
            Renderer bodyRenderer = GetComponent<Renderer>();
            if (bodyRenderer != null)
                bodyRenderer.material.color = Color.Lerp(new Color(0.55f, 0.12f, 0.08f), originalPaint, conditionPercent / 100f);
        }

        public void ConfigureDrivingVisuals(Transform wheel, Transform[] tyres, TextMesh display, Transform[] springs)
        {
            steeringWheel = wheel;
            wheelVisuals = tyres;
            speedDisplay = display;
            suspensionPivots = springs;
        }

        public void ConfigureWheelPhysics(CitygameWheelVehiclePhysics physics) { wheelPhysics = physics; }
        public void ConfigureCockpit(Transform anchor) { cockpitAnchor = anchor; }
        public void ConfigureHeadlights(Light[] lights) { headlights = lights; SetHeadlights(false); }

        public void ToggleHeadlights() { SetHeadlights(!headlightsOn); }

        public void SetHeadlights(bool enabled)
        {
            headlightsOn = enabled;
            if (headlights == null) return;
            for (int i = 0; i < headlights.Length; i++)
                if (headlights[i] != null) headlights[i].enabled = enabled;
        }
        public float DistanceTo(Vector3 point) => Vector3.Distance(transform.position, point);

        // Persist the player outside the vehicle so a reload never leaves them at a stale seat transform.
        public Vector3 GetSafePlayerSavePosition()
        {
            return occupied && exitPoint != null ? exitPoint.position + Vector3.up * 0.2f : transform.position;
        }

        public Vector3 GetSafePlayerSaveEulerAngles()
        {
            return occupied && exitPoint != null ? exitPoint.eulerAngles : transform.eulerAngles;
        }

        private void Awake()
        {
            Collider carCollider = GetComponent<Collider>();
            carCollider.isTrigger = false;
            Renderer bodyRenderer = GetComponent<Renderer>();
            if (bodyRenderer != null) originalPaint = bodyRenderer.material.color;
            body = GetComponent<Rigidbody>();
            if (body == null) body = gameObject.AddComponent<Rigidbody>();
            wheelPhysics = GetComponent<CitygameWheelVehiclePhysics>();
            body.isKinematic = wheelPhysics == null;
            body.useGravity = wheelPhysics != null;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = wheelPhysics != null ? CollisionDetectionMode.ContinuousDynamic : CollisionDetectionMode.ContinuousSpeculative;
            followCamera = FindObjectOfType<FollowCamera>();
            GameObject cameraTargetObject = new GameObject("Vehicle follow camera target");
            cameraTargetObject.transform.SetParent(transform, false);
            cameraTargetObject.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            cameraTarget = cameraTargetObject.transform;
            if (seatPoint == null)
            {
                GameObject seat = new GameObject("Driver Seat");
                seat.transform.SetParent(transform, false);
                seat.transform.localPosition = new Vector3(0f, 0.65f, 0.1f);
                seatPoint = seat.transform;
            }
            if (exitPoint == null)
            {
                GameObject exit = new GameObject("Exit Point");
                exit.transform.SetParent(transform, false);
                exit.transform.localPosition = new Vector3(-1.5f, 0f, 0f);
                exitPoint = exit.transform;
            }
        }

        private Vector2 driveInput;

        private void Update()
        {
            if (!occupied || occupant == null) return;

            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            driveInput = Vector2.ClampMagnitude(mobileDriveInput.sqrMagnitude > 0.001f ? mobileDriveInput : keyboard, 1f);
            if (wheelPhysics != null) wheelPhysics.SetDriveInput(driveInput);

            // Physics movement is handled in FixedUpdate; keep presentation and input
            // responsive to the rendered frame so steering and wheel visuals stay smooth.
            float steeringVisualTarget = driveInput.x;
            steeringVisual = Mathf.Lerp(steeringVisual, steeringVisualTarget, 1f - Mathf.Exp(-10f * Time.deltaTime));
            if (steeringWheel != null)
                steeringWheel.localRotation = Quaternion.Euler(0f, 0f, 90f + steeringVisual * steeringWheelAngle);

            if (wheelPhysics == null && wheelVisuals != null)
            {
                float roll = currentSpeed * 360f / (2f * Mathf.PI * 0.34f) * Time.deltaTime;
                for (int i = 0; i < wheelVisuals.Length; i++)
                {
                    if (wheelVisuals[i] == null) continue;
                    wheelVisuals[i].Rotate(Vector3.up, roll, Space.Self);
                    if (suspensionPivots != null && (i == 1 || i == 3) && suspensionPivots[i] != null)
                    {
                        Vector3 pivotAngles = suspensionPivots[i].localEulerAngles;
                        pivotAngles.y = -driveInput.x * 25f;
                        suspensionPivots[i].localEulerAngles = pivotAngles;
                    }
                }
            }

            if (speedDisplay != null)
                speedDisplay.text = Mathf.RoundToInt(SpeedKph).ToString("000") + " km/h\n" + currentGear + "  |  FUEL " + Mathf.RoundToInt(fuelPercent) + "%";
            UpdateSuspension();

            if (Input.GetKeyDown(KeyCode.E)) ExitVehicle();
            if (Input.GetKeyDown(KeyCode.C)) ToggleCameraView();
            if (Input.GetKeyDown(KeyCode.L)) ToggleHeadlights();
        }

        private void FixedUpdate()
        {
            if (!occupied || occupant == null) return;
            if (wheelPhysics != null)
            {
                currentSpeed = Mathf.Sign(driveInput.y) * wheelPhysics.SpeedKph / 3.6f;
                currentGear = driveInput.y < -0.08f ? "R" : (driveInput.y > 0.08f || wheelPhysics.SpeedKph > 0.5f ? "D" : "N");
                if (wheelPhysics.SpeedKph > 0.1f && fuelPercent > 0f)
                    fuelPercent = Mathf.Max(0f, fuelPercent - wheelPhysics.SpeedKph / 3.6f * Time.fixedDeltaTime * 0.0018f);
                if (fuelPercent <= 0f) wheelPhysics.SetDriveInput(Vector2.zero);
                return;
            }

            float throttle = driveInput.y;
            float steering = driveInput.x;
            float vehiclePower = Mathf.Lerp(0.45f, 1f, conditionPercent / 100f);
            float targetSpeed = throttle * driveSpeed * vehiclePower;
            bool brakingInput = Mathf.Abs(throttle) < 0.05f || (Mathf.Abs(currentSpeed) > 0.1f && Mathf.Sign(targetSpeed) != Mathf.Sign(currentSpeed));
            float rate = brakingInput ? braking : acceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);
            if (Mathf.Abs(currentSpeed) > 0.1f)
                fuelPercent = Mathf.Max(0f, fuelPercent - Mathf.Abs(currentSpeed) * Time.fixedDeltaTime * 0.0018f);
            if (fuelPercent <= 0f) currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, braking * Time.fixedDeltaTime);
            currentGear = throttle < -0.08f ? "R" : (throttle > 0.08f || Mathf.Abs(currentSpeed) > 0.1f ? "D" : "N");
            if (Mathf.Abs(currentSpeed) < 0.025f) currentSpeed = 0f;

            float steeringFactor = Mathf.Clamp01(Mathf.Abs(currentSpeed) / 2.5f);
            float yaw = -steering * turnSpeed * steeringFactor * Mathf.Sign(currentSpeed == 0f ? 1f : currentSpeed) * Time.fixedDeltaTime;
            Quaternion nextRotation = body != null ? body.rotation * Quaternion.Euler(0f, yaw, 0f) : transform.rotation * Quaternion.Euler(0f, yaw, 0f);
            Vector3 nextPosition = transform.position + transform.right * currentSpeed * Time.fixedDeltaTime;
            if (body != null)
            {
                body.MoveRotation(nextRotation);
                body.MovePosition(nextPosition);
            }
            else
            {
                transform.rotation = nextRotation;
                transform.position = nextPosition;
            }
        }

        private void UpdateSuspension()
        {
            if (suspensionPivots == null) return;
            for (int i = 0; i < suspensionPivots.Length; i++)
            {
                Transform spring = suspensionPivots[i];
                if (spring == null) continue;
                Vector3 origin = spring.position + transform.up * 0.42f;
                int hitCount = Physics.RaycastNonAlloc(origin, -transform.up, suspensionHits, 0.95f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                float target = suspensionRest[i];
                float nearest = float.MaxValue;
                for (int h = 0; h < hitCount; h++)
                {
                    Transform hitTransform = suspensionHits[h].transform;
                    if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
                    if (suspensionHits[h].distance < nearest)
                    {
                        nearest = suspensionHits[h].distance;
                        target = suspensionRest[i] + Mathf.Clamp(0.89f - nearest, -0.16f, 0.16f);
                    }
                }
                Vector3 local = spring.localPosition;
                local.y = Mathf.Lerp(local.y, target, 1f - Mathf.Exp(-14f * Time.deltaTime));
                spring.localPosition = local;
            }
        }

        public void SetMobileDriveInput(Vector2 value) { mobileDriveInput = Vector2.ClampMagnitude(value, 1f); }

        public void ToggleCameraView()
        {
            if (!occupied || followCamera == null || cockpitAnchor == null) return;
            cockpitView = !cockpitView;
            followCamera.SetCockpitView(cockpitAnchor, cockpitView);
            if (!cockpitView) followCamera.SetTarget(cameraTarget != null ? cameraTarget : transform);
        }

        public bool Enter(ThirdPersonMotor player)
        {
            if (occupied || player == null || DistanceTo(player.transform.position) > 3.5f) return false;
            occupant = player;
            occupied = true;
            occupant.SetRiding(true);
            occupant.transform.SetParent(seatPoint, false);
            occupant.transform.localPosition = Vector3.zero;
            occupant.transform.localRotation = Quaternion.identity;
            if (followCamera != null)
            {
                followCamera.SetTarget(cameraTarget != null ? cameraTarget : transform);
                followCamera.SetCockpitView(cockpitAnchor, false);
            }
            cockpitView = false;
            return true;
        }

        public void ExitVehicle()
        {
            if (!occupied || occupant == null) return;
            occupant.transform.SetParent(null, true);
            occupant.transform.position = exitPoint.position + Vector3.up * 0.2f;
            occupant.SetRiding(false);
            cockpitView = false;
            if (followCamera != null)
            {
                followCamera.SetCockpitView(null, false);
                followCamera.SetTarget(occupant.transform);
            }
            occupant = null;
            occupied = false;
            mobileDriveInput = Vector2.zero;
            currentSpeed = 0f;
            if (speedDisplay != null) speedDisplay.text = "000 km/h\nN  |  FUEL " + Mathf.RoundToInt(fuelPercent) + "%";
        }
    }
}
