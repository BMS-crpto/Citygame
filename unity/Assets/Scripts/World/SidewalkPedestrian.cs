using UnityEngine;
using Citygame.Player;

namespace Citygame.World
{
    /// <summary>
    /// Ambient sidewalk citizen behaviour: varied walking pace, natural pauses,
    /// look-around moments and bounded movement. Lightweight for mobile crowds.
    /// </summary>
    public sealed class SidewalkPedestrian : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 1.1f;
        [SerializeField] private float minX = -38f;
        [SerializeField] private float maxX = 38f;
        [SerializeField] private float sidewalkZ = 9.5f;

        private int direction = 1;
        private float phase;
        private float personalSpeed;
        private float pauseClock;
        private float lookYaw;
        private float laneOffset;
        private float turnBlend = 7f;
        private Quaternion facing;
        private enum CitizenState { Walking, Pausing, Looking }
        private CitizenState state;
        private ProceduralCitizenVisual citizenVisual;
        private CitygameCharacterAnimationDriver importedAnimation;

        public void Configure(float left, float right, float sidewalk)
        {
            minX = left;
            maxX = right;
            sidewalkZ = sidewalk;
        }

        private void Start()
        {
            citizenVisual = GetComponentInChildren<ProceduralCitizenVisual>();
            importedAnimation = GetComponentInChildren<CitygameCharacterAnimationDriver>();
            phase = Random.Range(0f, 6.28f);
            direction = Random.value > 0.5f ? 1 : -1;
            personalSpeed = speed * Random.Range(0.72f, 1.32f);
            laneOffset = Random.Range(-0.28f, 0.28f);
            float groundOffset = citizenVisual != null ? 0f : 0.9f;
            transform.position = new Vector3(Random.Range(minX, maxX), groundOffset, sidewalkZ + laneOffset);
            SetFacing();
            SchedulePause();
            UpdateLocomotion();
        }

        private void Update()
        {
            UpdatePlayerAwareness();
            if (attentionClock > 0f)
            {
                attentionClock -= Time.deltaTime;
                if (nearbyPlayer != null)
                {
                    Vector3 toPlayer = nearbyPlayer.position - transform.position;
                    toPlayer.y = 0f;
                    if (toPlayer.sqrMagnitude > 0.04f)
                    {
                        Quaternion lookAtPlayer = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
                        transform.rotation = Quaternion.Slerp(transform.rotation, lookAtPlayer, 6f * Time.deltaTime);
                    }
                }
                UpdateLocomotion();
                return;
            }
            if (state == CitizenState.Pausing)
            {
                pauseClock -= Time.deltaTime;
                if (pauseClock <= 0f)
                {
                    state = CitizenState.Looking;
                    pauseClock = Random.Range(0.45f, 1.3f);
                    lookYaw = Random.Range(-32f, 32f);
                }
                UpdateLocomotion();
                return;
            }

            if (state == CitizenState.Looking)
            {
                pauseClock -= Time.deltaTime;
                Quaternion look = facing * Quaternion.Euler(0f, lookYaw, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 5f * Time.deltaTime);
                if (pauseClock <= 0f)
                {
                    state = CitizenState.Walking;
                    SetFacing();
                    SchedulePause();
                }
                UpdateLocomotion();
                return;
            }

            float pace = personalSpeed * (0.92f + Mathf.Sin(Time.time * 0.7f + phase) * 0.08f);
            Vector3 step = Vector3.right * direction * pace * Time.deltaTime;
            Vector3 nextPosition = transform.position + step;
            if (nextPosition.x >= maxX)
            {
                nextPosition.x = maxX;
                direction = -1;
                SetFacing();
                SchedulePause();
            }
            else if (nextPosition.x <= minX)
            {
                nextPosition.x = minX;
                direction = 1;
                SetFacing();
                SchedulePause();
            }

            transform.position = nextPosition;
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnBlend * Time.deltaTime);
            UpdateLocomotion();
        }

        private void UpdatePlayerAwareness()
        {
            if (awarenessCooldownClock > 0f)
                awarenessCooldownClock -= Time.deltaTime;
            awarenessScanClock -= Time.deltaTime;
            if (awarenessScanClock > 0f || awarenessCooldownClock > 0f) return;
            awarenessScanClock = 0.45f;

            ThirdPersonMotor[] players = FindObjectsByType<ThirdPersonMotor>(FindObjectsSortMode.None);
            float radiusSquared = awarenessRadius * awarenessRadius;
            Transform closest = null;
            float closestDistance = radiusSquared;
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i] == null || players[i].transform == transform) continue;
                float distance = (players[i].transform.position - transform.position).sqrMagnitude;
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = players[i].transform;
                }
            }

            if (closest == null) return;
            nearbyPlayer = closest;
            attentionClock = attentionDuration;
            awarenessCooldownClock = awarenessCooldown;
            state = CitizenState.Looking;
            pauseClock = attentionDuration;
            UpdateLocomotion();
        }

        private void UpdateLocomotion()
        {
            if (citizenVisual == null) citizenVisual = GetComponentInChildren<ProceduralCitizenVisual>(true);
            if (importedAnimation == null)
                importedAnimation = GetComponentInChildren<CitygameCharacterAnimationDriver>(true);
            bool walking = state == CitizenState.Walking;
            if (citizenVisual != null) citizenVisual.SetLocomotion(walking);
            if (importedAnimation != null) importedAnimation.SetLocomotion(walking, personalSpeed / Mathf.Max(0.1f, speed));
        }

        private void OnValidate()
        {
            if (maxX < minX) maxX = minX;
            speed = Mathf.Max(0.1f, speed);
        }

        private void SchedulePause()
        {
            // Not every citizen pauses at every endpoint; routines remain varied.
            if (Random.value < 0.58f)
            {
                state = CitizenState.Pausing;
                pauseClock = Random.Range(0.8f, 2.8f);
            }
            else state = CitizenState.Walking;
        }

        private void SetFacing()
        {
            facing = Quaternion.Euler(0f, direction > 0 ? 90f : -90f, 0f);
        }
    }
}
