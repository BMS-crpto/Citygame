using UnityEngine;
using Citygame.Player;

namespace Citygame.Game
{
    [RequireComponent(typeof(Collider))]
    public sealed class MissionObjectiveZone : MonoBehaviour
    {
        private CitygameMissionDirector director;
        private string objectiveId;
        private bool consumed;

        public void Configure(CitygameMissionDirector missionDirector, string id)
        {
            director = missionDirector;
            objectiveId = id;
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (consumed || director == null || !director.HasActiveMission) return;
            if (other.GetComponentInParent<ThirdPersonMotor>() == null) return;
            consumed = director.ReportObjectiveProgress(objectiveId);
            if (consumed) gameObject.SetActive(false);
        }
    }
}