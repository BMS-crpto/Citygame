using UnityEngine;

namespace Citygame.World
{
    /// <summary>Small ambient indoor NPC movement contained within a generated shop.</summary>
    public sealed class InteriorNpc : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 0.45f;
        [SerializeField] private Vector2 roomXBounds = new Vector2(-4.8f, 4.8f);
        [SerializeField] private Vector2 roomZBounds = new Vector2(-3.8f, 3.8f);
        private Vector3 destination;
        private float pauseClock;
        private float personalSpeed;
        private float lookClock;
        private ProceduralCitizenVisual citizenVisual;
        private CitygameCharacterAnimationDriver importedAnimation;

        private void Start()
        {
            citizenVisual = GetComponentInChildren<ProceduralCitizenVisual>();
            importedAnimation = GetComponentInChildren<CitygameCharacterAnimationDriver>();
            personalSpeed = moveSpeed * Random.Range(0.75f, 1.3f);
            pauseClock = Random.Range(0.2f, 1.4f);
            ChooseDestination();
            UpdateLocomotion(false);
        }

        private void Update()
        {
            if (pauseClock > 0f)
            {
                pauseClock -= Time.deltaTime;
                if (lookClock > 0f)
                {
                    lookClock -= Time.deltaTime;
                    transform.Rotate(0f, Mathf.Sin(Time.time * 1.7f) * 12f * Time.deltaTime, 0f);
                }
                UpdateLocomotion(false);
                return;
            }

            Vector3 position = transform.localPosition;
            Vector3 target = new Vector3(destination.x, position.y, destination.z);
            position = Vector3.MoveTowards(position, target, personalSpeed * Time.deltaTime);
            position.x = Mathf.Clamp(position.x, roomXBounds.x, roomXBounds.y);
            position.z = Mathf.Clamp(position.z, roomZBounds.x, roomZBounds.y);
            transform.localPosition = position;

            Vector3 direction = target - position;
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

            bool moving = Vector3.Distance(position, target) >= 0.15f;
            UpdateLocomotion(moving);
            if (!moving)
            {
                pauseClock = Random.Range(1.2f, 3.8f);
                lookClock = Random.Range(0.25f, pauseClock);
                ChooseDestination();
            }
        }

        private void UpdateLocomotion(bool moving)
        {
            if (citizenVisual == null) citizenVisual = GetComponentInChildren<ProceduralCitizenVisual>(true);
            if (importedAnimation == null)
                importedAnimation = GetComponentInChildren<CitygameCharacterAnimationDriver>(true);
            if (citizenVisual != null) citizenVisual.SetLocomotion(moving);
            if (importedAnimation != null) importedAnimation.SetLocomotion(moving, personalSpeed / Mathf.Max(0.1f, moveSpeed));
        }

        private void ChooseDestination()
        {
            destination = new Vector3(
                Random.Range(roomXBounds.x, roomXBounds.y),
                transform.localPosition.y,
                Random.Range(roomZBounds.x, roomZBounds.y));
        }
    }
}
