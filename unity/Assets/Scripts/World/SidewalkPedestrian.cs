using UnityEngine;

namespace Citygame.World
{
    /// <summary>Lightweight sidewalk pedestrian for the greybox scene (no NavMesh required).</summary>
    public sealed class SidewalkPedestrian : MonoBehaviour
    {
        [SerializeField] private float speed = 1.1f;
        [SerializeField] private float minX = -38f;
        [SerializeField] private float maxX = 38f;
        [SerializeField] private float sidewalkZ = 9.5f;
        public void Configure(float left, float right, float sidewalk)
        {
            minX = left;
            maxX = right;
            sidewalkZ = sidewalk;
        }

        private int direction = 1;
        private float phase;

        private void Start()
        {
            phase = Random.Range(0f, 6.28f);
            direction = Random.value > 0.5f ? 1 : -1;
            float groundOffset = GetComponent<ProceduralCitizenVisual>() != null ? 0f : 0.9f;
            transform.position = new Vector3(Random.Range(minX, maxX), groundOffset, sidewalkZ);
        }

        private void Update()
        {
            float pace = speed * (0.85f + Mathf.Sin(Time.time + phase) * 0.15f);
            Vector3 step = Vector3.right * direction * pace * Time.deltaTime;
            Vector3 nextPosition = transform.position + step;
            // Clamp at the sidewalk endpoints so frame-rate spikes cannot push
            // pedestrians beyond the walkable strip or cause boundary jitter.
            if (nextPosition.x >= maxX)
            {
                nextPosition.x = maxX;
                direction = -1;
            }
            else if (nextPosition.x <= minX)
            {
                nextPosition.x = minX;
                direction = 1;
            }
            transform.position = nextPosition;
            transform.rotation = Quaternion.Euler(0f, direction > 0 ? 90f : -90f, 0f);
        }
    }
}
