using UnityEngine;

namespace Citygame.World
{
    /// <summary>Animated side doors for vehicle entry/exit presentation.</summary>
    [DisallowMultipleComponent]
    public sealed class CarDoorController : MonoBehaviour
    {
        private Transform[] hinges;
        private Quaternion[] closedRotations;
        private bool open;
        private float blend;

        public bool IsOpen => open;

        public void Configure(Transform[] doorHinges)
        {
            hinges = doorHinges;
            if (hinges == null) return;
            closedRotations = new Quaternion[hinges.Length];
            for (int i = 0; i < hinges.Length; i++)
                if (hinges[i] != null) closedRotations[i] = hinges[i].localRotation;
        }

        public void ToggleDoors() { open = !open; }
        public void SetDoorsOpen(bool value) { open = value; }

        private void Update()
        {
            if (hinges == null || closedRotations == null) return;
            blend = Mathf.MoveTowards(blend, open ? 1f : 0f, Time.deltaTime * 2.8f);
            for (int i = 0; i < hinges.Length; i++)
            {
                if (hinges[i] == null) continue;
                float side = hinges[i].localPosition.z < 0f ? -1f : 1f;
                float angle = (i % 2 == 0 ? 1f : -1f) * side * 58f * blend;
                hinges[i].localRotation = closedRotations[i] * Quaternion.Euler(0f, angle, 0f);
            }
        }
    }
}
