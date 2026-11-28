using System;
using System.Collections.Generic;
using UnityEngine;
using Citygame.Player;

namespace Citygame.Game
{
    public enum MissionObjectiveType { Investigate, ReachLocation, Interact, Collect, Escort, Extract }

    [Serializable]
    public sealed class MissionObjective
    {
        public string id;
        public string title;
        public MissionObjectiveType type;
        [Min(1)] public int requiredProgress = 1;
        [NonSerialized] public int progress;
        public bool IsComplete => progress >= Mathf.Max(1, requiredProgress);
    }

    [Serializable]
    public sealed class CityMissionDefinition
    {
        public string id;
        public string title;
        [TextArea] public string briefing;
        [Min(0)] public int reward;
        public MissionAbility[] abilities;
        public MissionObjective[] objectives;
    }

    public sealed class CitygameMissionDirector : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private MissionAbilityController abilities;
        [SerializeField] private CityMissionDefinition[] missions =
        {
            new CityMissionDefinition { id = "missing-briefcase", title = "The Missing Briefcase",
                briefing = "Investigate the office district, locate the briefcase and reach the safe meeting point.",
                reward = 2500,
                abilities = new[] { MissionAbility.Invisibility, MissionAbility.LightningDash, MissionAbility.Teleport },
                objectives = new[] {
                    new MissionObjective { id = "inspect-office", title = "Investigate the office district", type = MissionObjectiveType.Investigate },
                    new MissionObjective { id = "find-case", title = "Locate the missing briefcase", type = MissionObjectiveType.Collect },
                    new MissionObjective { id = "safe-meeting", title = "Reach the safe meeting point", type = MissionObjectiveType.Extract }
                } },
            new CityMissionDefinition { id = "midnight-surveillance", title = "Midnight Surveillance",
                briefing = "Observe the meeting area and report the evidence without raising an alarm.",
                reward = 3200,
                abilities = new[] { MissionAbility.Invisibility, MissionAbility.SuperSpeed, MissionAbility.SonicPulse },
                objectives = new[] {
                    new MissionObjective { id = "reach-overlook", title = "Reach the observation point", type = MissionObjectiveType.ReachLocation },
                    new MissionObjective { id = "observe-meeting", title = "Complete the observation", type = MissionObjectiveType.Investigate },
                    new MissionObjective { id = "deliver-report", title = "Deliver the report", type = MissionObjectiveType.Interact }
                } },
            new CityMissionDefinition { id = "safe-extraction", title = "Safe Extraction",
                briefing = "Find a stranded contact and escort them to the marked safe location.",
                reward = 4000,
                abilities = new[] { MissionAbility.EnergyShield, MissionAbility.Regeneration, MissionAbility.LightningDash },
                objectives = new[] {
                    new MissionObjective { id = "find-contact", title = "Find the contact", type = MissionObjectiveType.Investigate },
                    new MissionObjective { id = "escort-contact", title = "Escort the contact", type = MissionObjectiveType.Escort },
                    new MissionObjective { id = "reach-safehouse", title = "Reach the safehouse", type = MissionObjectiveType.Extract }
                } }
        };

        private CityMissionDefinition activeMission;
        private string notice = "Choose a mission to begin.";
        private bool showMissionPanel = true;
        private readonly List<GameObject> objectiveMarkers = new List<GameObject>();

        public bool HasActiveMission => activeMission != null;
        public string ActiveMissionId => activeMission != null ? activeMission.id : string.Empty;
        public event Action<string> MissionStarted;
        public event Action<string, int> MissionCompleted;
        public event Action<string> MissionEnded;

        private void Awake()
        {
            if (player == null)
            {
                ThirdPersonMotor motor = FindObjectOfType<ThirdPersonMotor>();
                if (motor != null) player = motor.transform;
            }
            if (abilities == null && player != null) abilities = player.GetComponent<MissionAbilityController>();
        }

        public bool StartMission(string missionId)
        {
            if (activeMission != null || string.IsNullOrWhiteSpace(missionId)) return false;
            CityMissionDefinition mission = Array.Find(missions, item => item != null && item.id == missionId);
            if (mission == null || mission.objectives == null || mission.objectives.Length == 0) return false;
            if (abilities == null && player != null) abilities = player.GetComponent<MissionAbilityController>();
            if (abilities == null || !abilities.BeginMission(mission.id, mission.abilities))
            {
                notice = "Mission abilities could not be initialised.";
                return false;
            }
            activeMission = mission;
            foreach (MissionObjective objective in activeMission.objectives)
                if (objective != null) objective.progress = 0;
            BuildObjectiveMarkers();
            notice = "Mission started: " + mission.title;
            MissionStarted?.Invoke(mission.id);
            return true;
        }

        public bool ReportObjectiveProgress(string objectiveId, int amount = 1)
        {
            if (activeMission == null || string.IsNullOrWhiteSpace(objectiveId) || amount <= 0) return false;
            MissionObjective objective = Array.Find(activeMission.objectives, item => item != null && item.id == objectiveId);
            if (objective == null || objective.IsComplete) return false;
            objective.progress = Mathf.Min(objective.requiredProgress, objective.progress + amount);
            notice = objective.title + " (" + objective.progress + "/" + objective.requiredProgress + ")";
            if (AllObjectivesComplete()) CompleteActiveMission();
            return true;
        }

        public void EndActiveMission()
        {
            if (activeMission == null) return;
            string id = activeMission.id;
            activeMission = null;
            ClearObjectiveMarkers();
            if (abilities != null) abilities.EndMission();
            notice = "Mission ended.";
            MissionEnded?.Invoke(id);
        }

        private bool AllObjectivesComplete()
        {
            if (activeMission == null || activeMission.objectives == null) return false;
            foreach (MissionObjective objective in activeMission.objectives)
                if (objective == null || !objective.IsComplete) return false;
            return true;
        }

        private void CompleteActiveMission()
        {
            CityMissionDefinition completed = activeMission;
            activeMission = null;
            ClearObjectiveMarkers();
            if (abilities != null) abilities.EndMission();
            CitygameRuntime runtime = FindObjectOfType<CitygameRuntime>();
            if (runtime != null) runtime.AddMissionReward(completed.reward);
            notice = "Mission complete: " + completed.title + " - Reward N" + completed.reward.ToString("N0");
            MissionCompleted?.Invoke(completed.id, completed.reward);
        }

        private void BuildObjectiveMarkers()
        {
            ClearObjectiveMarkers();
            if (player == null || activeMission == null || activeMission.objectives == null) return;
            Vector3 forward = Vector3.ProjectOnPlane(player.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

            for (int i = 0; i < activeMission.objectives.Length; i++)
            {
                MissionObjective objective = activeMission.objectives[i];
                if (objective == null) continue;
                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                marker.name = "Mission Objective - " + objective.title;
                marker.transform.position = player.position + forward * (12f + i * 11f) + right * ((i % 2 == 0) ? 4f : -4f);
                marker.transform.position = new Vector3(marker.transform.position.x, 0.15f, marker.transform.position.z);
                marker.transform.localScale = new Vector3(2.6f, 0.12f, 2.6f);
                Collider trigger = marker.GetComponent<Collider>();
                trigger.isTrigger = true;
                Renderer renderer = marker.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = new Color(0.12f, 0.78f, 0.92f, 1f);
                }
                MissionObjectiveZone zone = marker.AddComponent<MissionObjectiveZone>();
                zone.Configure(this, objective.id);
                objectiveMarkers.Add(marker);
            }
        }

        private void ClearObjectiveMarkers()
        {
            for (int i = 0; i < objectiveMarkers.Count; i++)
                if (objectiveMarkers[i] != null) Destroy(objectiveMarkers[i]);
            objectiveMarkers.Clear();
        }

        private void OnDestroy()
        {
            ClearObjectiveMarkers();
        }

        private void OnGUI()
        {
            if (missions == null || missions.Length == 0) return;
            float scale = Mathf.Clamp(Screen.width / 900f, 0.72f, 1.15f);
            Matrix4x4 oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = 310f, x = Screen.width / scale - 324f, y = 66f;
            GUI.color = new Color(0.035f, 0.055f, 0.085f, 0.94f);
            GUI.Box(new Rect(x, y, width, showMissionPanel ? (activeMission == null ? 260f : 300f) : 42f), GUIContent.none);
            GUI.color = Color.white;
            if (GUI.Button(new Rect(x + 8f, y + 6f, width - 16f, 30f), showMissionPanel ? "MISSIONS v" : "MISSIONS >"))
                showMissionPanel = !showMissionPanel;
            if (showMissionPanel)
            {
                float rowY = y + 44f;
                if (activeMission == null)
                {
                    foreach (CityMissionDefinition mission in missions)
                    {
                        if (mission == null) continue;
                        if (GUI.Button(new Rect(x + 8f, rowY, width - 16f, 48f), mission.title + "\nReward N" + mission.reward.ToString("N0")))
                            StartMission(mission.id);
                        rowY += 54f;
                    }
                }
                else
                {
                    GUI.Label(new Rect(x + 10f, rowY, width - 20f, 38f), activeMission.title);
                    rowY += 38f;
                    foreach (MissionObjective objective in activeMission.objectives)
                    {
                        if (objective == null) continue;
                        GUI.Label(new Rect(x + 12f, rowY, width - 24f, 25f),
                            (objective.IsComplete ? "[DONE] " : "[ ] ") + objective.title + " (" + objective.progress + "/" + objective.requiredProgress + ")");
                        rowY += 25f;
                    }
                    if (GUI.Button(new Rect(x + 8f, rowY + 4f, width - 16f, 34f), "ABANDON MISSION"))
                        EndActiveMission();
                }
            }
            GUI.color = new Color(0.7f, 0.9f, 0.85f);
            GUI.Label(new Rect(x + 8f, y + (showMissionPanel ? (activeMission == null ? 224f : 264f) : 42f), width - 16f, 32f), notice);
            GUI.color = Color.white;
            GUI.matrix = oldMatrix;
        }
    }
}