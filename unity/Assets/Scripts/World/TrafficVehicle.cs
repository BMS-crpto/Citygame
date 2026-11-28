using UnityEngine;

namespace Citygame.World
{
    /// <summary>Ambient lane traffic with junction yielding and basic vehicle following.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class TrafficVehicle : MonoBehaviour
    {
        [SerializeField] private float speed = 5.5f;
        private float minX;
        private float maxX;
        private float laneZ;
        private int direction = 1;
        private float currentSpeed;
        private float phaseOffset;
        private DayNightCycle dayNightCycle;
        private Light[] headlamps;
        private Light[] brakeLamps;
        private float lightCheckClock;
        private float trafficSensorClock;
        private float cachedFollowSpeed;

        public void Configure(float left, float right, float z, int travelDirection, float cruiseSpeed)
        {
            minX = left;
            maxX = right;
            laneZ = z;
            direction = travelDirection >= 0 ? 1 : -1;
            speed = Mathf.Max(1f, cruiseSpeed);
            currentSpeed = speed;
            cachedFollowSpeed = speed;
            phaseOffset = Random.Range(0f, 18f);
            transform.position = new Vector3(direction > 0 ? minX : maxX, 0.62f, laneZ);
            transform.rotation = Quaternion.Euler(0f, direction > 0 ? 0f : 180f, 0f);
        }

        private void Awake()
        {
            dayNightCycle = FindObjectOfType<DayNightCycle>();
            headlamps = new Light[2];
            brakeLamps = new Light[2];
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -0.52f : 0.52f;
                headlamps[i] = CreateLamp("Traffic headlamp", new Vector3(1.72f, 0.12f, side),
                    new Color(1f, 0.86f, 0.62f), LightType.Spot, 1.15f, 13f, 52f, 90f);
                brakeLamps[i] = CreateLamp("Traffic brake lamp", new Vector3(-1.72f, 0.12f, side),
                    new Color(1f, 0.025f, 0.012f), LightType.Point, 0.55f, 3.2f, 0f, 0f);
                brakeLamps[i].enabled = false;
            }
        }

        private Light CreateLamp(string lampName, Vector3 localPosition, Color tint,
            LightType type, float intensity, float range, float angle, float yaw)
        {
            GameObject lampObject = new GameObject(lampName);
            lampObject.transform.SetParent(transform, false);
            lampObject.transform.localPosition = localPosition;
            lampObject.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Light lamp = lampObject.AddComponent<Light>();
            lamp.type = type;
            lamp.color = tint;
            lamp.intensity = intensity;
            lamp.range = range;
            if (type == LightType.Spot) lamp.spotAngle = angle;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        private void UpdateVehicleLights()
        {
            lightCheckClock -= Time.deltaTime;
            if (lightCheckClock > 0f) return;
            lightCheckClock = 1f;
            if (dayNightCycle == null) dayNightCycle = FindObjectOfType<DayNightCycle>();
            if (dayNightCycle == null || headlamps == null) return;

            float hour = dayNightCycle.CurrentHour;
            bool night = hour >= 18.5f || hour < 6.5f;
            for (int i = 0; i < headlamps.Length; i++)
                if (headlamps[i] != null) headlamps[i].enabled = night;
        }

        private void Update()
        {
            UpdateVehicleLights();
            Vector3 p = transform.position;
            float targetSpeed = speed;

            // Stop briefly at the marked connector junctions during the red phase.
            float cycle = Mathf.Repeat(Time.time + phaseOffset, 18f);
            bool redSignal = cycle > 10f && cycle < 14f;
            if (redSignal && (Mathf.Abs(p.x - (minX + 8f)) < 3.8f || Mathf.Abs(p.x - (maxX - 8f)) < 3.8f))
                targetSpeed = 0f;

            // Traffic sensors run at 8 Hz rather than every rendered frame.
            // This reduces physics queries substantially on mobile without
            // changing the visual update rate or vehicle acceleration response.
            trafficSensorClock -= Time.deltaTime;
            if (trafficSensorClock <= 0f)
            {
                trafficSensorClock = 0.125f;
                cachedFollowSpeed = speed;

                // Start beyond the front bumper so the ray does not begin inside
                // this vehicle's own collider.
                Vector3 forward = direction > 0 ? Vector3.right : Vector3.left;
                Vector3 sensorOrigin = transform.position + forward * 1.9f + Vector3.up * 0.04f;
                const float sensorDistance = 8f;
                if (Physics.Raycast(sensorOrigin, forward, out RaycastHit hit, sensorDistance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    TrafficVehicle other = hit.collider.GetComponentInParent<TrafficVehicle>();
                    if (other != null && other != this && other.direction == direction &&
                        Mathf.Abs(other.laneZ - laneZ) <= 1.2f)
                    {
                        const float safeGap = 2.2f;
                        cachedFollowSpeed = Mathf.Clamp((hit.distance - safeGap) / 3.5f, 0f, 1f) * speed;
                    }
                }
            }

            targetSpeed = Mathf.Min(targetSpeed, cachedFollowSpeed);

            bool braking = targetSpeed < currentSpeed - 0.15f;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, (targetSpeed < currentSpeed ? 8f : 2.5f) * Time.deltaTime);
            if (brakeLamps != null)
                for (int i = 0; i < brakeLamps.Length; i++)
                    if (brakeLamps[i] != null) brakeLamps[i].enabled = braking;
            p.x += direction * currentSpeed * Time.deltaTime;
            if (direction > 0 && p.x > maxX) p.x = minX;
            else if (direction < 0 && p.x < minX) p.x = maxX;
            p.z = laneZ;
            transform.position = p;
        }
    }
}