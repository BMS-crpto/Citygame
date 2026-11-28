using System;
using System.Collections.Generic;
using UnityEngine;

namespace Citygame.Game
{
    public enum MissionAbility
    {
        LightningDash,
        Invisibility,
        EnergyShield,
        SuperSpeed,
        Teleport,
        Telekinesis,
        Regeneration,
        SonicPulse
    }

    /// <summary>
    /// Mission-scoped ability rules. This component deliberately has no free-roam
    /// activation path: a mission controller must explicitly open an ability session.
    /// Networked missions must call this only after server-authoritative validation.
    /// </summary>
    public sealed class MissionAbilityController : MonoBehaviour
    {
        [Serializable]
        private sealed class AbilityRule
        {
            public MissionAbility ability;
            [Min(0f)] public float cooldownSeconds;
            [Min(0f)] public float energyCost;
            [Min(0f)] public float activeSeconds;
        }

        [Header("Mission energy")]
        [SerializeField, Min(1f)] private float maximumEnergy = 100f;
        [SerializeField, Min(0f)] private float energyRegenerationPerSecond = 8f;
        [SerializeField] private AbilityRule[] rules =
        {
            new AbilityRule { ability = MissionAbility.LightningDash, cooldownSeconds = 8f, energyCost = 18f, activeSeconds = 0.35f },
            new AbilityRule { ability = MissionAbility.Invisibility, cooldownSeconds = 25f, energyCost = 30f, activeSeconds = 5f },
            new AbilityRule { ability = MissionAbility.EnergyShield, cooldownSeconds = 20f, energyCost = 25f, activeSeconds = 4f },
            new AbilityRule { ability = MissionAbility.SuperSpeed, cooldownSeconds = 15f, energyCost = 22f, activeSeconds = 5f },
            new AbilityRule { ability = MissionAbility.Teleport, cooldownSeconds = 30f, energyCost = 35f, activeSeconds = 0f },
            new AbilityRule { ability = MissionAbility.Telekinesis, cooldownSeconds = 18f, energyCost = 20f, activeSeconds = 3f },
            new AbilityRule { ability = MissionAbility.Regeneration, cooldownSeconds = 35f, energyCost = 28f, activeSeconds = 5f },
            new AbilityRule { ability = MissionAbility.SonicPulse, cooldownSeconds = 22f, energyCost = 24f, activeSeconds = 0.5f }
        };

        private readonly Dictionary<MissionAbility, float> cooldownEnds = new Dictionary<MissionAbility, float>();
        private readonly Dictionary<MissionAbility, float> activeEnds = new Dictionary<MissionAbility, float>();
        private readonly HashSet<MissionAbility> allowed = new HashSet<MissionAbility>();
        private readonly Dictionary<MissionAbility, AbilityRule> ruleLookup = new Dictionary<MissionAbility, AbilityRule>();
        private float energy;
        private string activeMissionId = string.Empty;

        public event Action<MissionAbility> AbilityActivated;
        public event Action<MissionAbility> AbilityExpired;
        public event Action MissionSessionEnded;

        public bool IsMissionActive => !string.IsNullOrEmpty(activeMissionId);
        public string ActiveMissionId => activeMissionId;
        public float Energy => energy;
        public float MaximumEnergy => maximumEnergy;

        private void Awake()
        {
            energy = maximumEnergy;
            RebuildRuleLookup();
        }

        private void OnValidate()
        {
            maximumEnergy = Mathf.Max(1f, maximumEnergy);
            energyRegenerationPerSecond = Mathf.Max(0f, energyRegenerationPerSecond);
            RebuildRuleLookup();
        }

        private void Update()
        {
            if (!IsMissionActive) return;

            energy = Mathf.Min(maximumEnergy, energy + energyRegenerationPerSecond * Time.deltaTime);
            if (activeEnds.Count == 0) return;

            List<MissionAbility> expired = null;
            foreach (KeyValuePair<MissionAbility, float> pair in activeEnds)
            {
                if (Time.time < pair.Value) continue;
                if (expired == null) expired = new List<MissionAbility>();
                expired.Add(pair.Key);
            }

            if (expired == null) return;
            for (int i = 0; i < expired.Count; i++)
            {
                activeEnds.Remove(expired[i]);
                AbilityExpired?.Invoke(expired[i]);
            }
        }

        /// <summary>Called by a validated mission flow when a mission begins.</summary>
        public bool BeginMission(string missionId, params MissionAbility[] missionAbilities)
        {
            if (string.IsNullOrWhiteSpace(missionId) || missionAbilities == null || missionAbilities.Length == 0)
                return false;

            EndMission();
            activeMissionId = missionId.Trim();
            for (int i = 0; i < missionAbilities.Length; i++)
            {
                if (ruleLookup.ContainsKey(missionAbilities[i]))
                    allowed.Add(missionAbilities[i]);
            }

            if (allowed.Count == 0)
            {
                activeMissionId = string.Empty;
                return false;
            }

            energy = maximumEnergy;
            return true;
        }

        /// <summary>Closes the session and clears all temporary mission ability state.</summary>
        public void EndMission()
        {
            bool wasActive = IsMissionActive;
            activeMissionId = string.Empty;
            allowed.Clear();
            cooldownEnds.Clear();
            activeEnds.Clear();
            energy = maximumEnergy;
            if (wasActive) MissionSessionEnded?.Invoke();
        }

        public bool TryActivate(MissionAbility ability)
        {
            if (!IsMissionActive || !allowed.Contains(ability)) return false;
            if (!ruleLookup.TryGetValue(ability, out AbilityRule rule)) return false;
            if (GetCooldownRemaining(ability) > 0f || energy < rule.energyCost) return false;

            energy = Mathf.Max(0f, energy - rule.energyCost);
            cooldownEnds[ability] = Time.time + rule.cooldownSeconds;
            if (rule.activeSeconds > 0f)
                activeEnds[ability] = Time.time + rule.activeSeconds;
            AbilityActivated?.Invoke(ability);
            return true;
        }

        public bool IsAllowed(MissionAbility ability)
        {
            return IsMissionActive && allowed.Contains(ability);
        }

        public bool IsActive(MissionAbility ability)
        {
            return IsAllowed(ability) && activeEnds.TryGetValue(ability, out float end) && Time.time < end;
        }

        public float GetCooldownRemaining(MissionAbility ability)
        {
            if (!IsMissionActive || !cooldownEnds.TryGetValue(ability, out float end)) return 0f;
            return Mathf.Max(0f, end - Time.time);
        }

        public float GetEnergyCost(MissionAbility ability)
        {
            return ruleLookup.TryGetValue(ability, out AbilityRule rule) ? rule.energyCost : 0f;
        }

        public float GetActiveDuration(MissionAbility ability)
        {
            return ruleLookup.TryGetValue(ability, out AbilityRule rule) ? rule.activeSeconds : 0f;
        }

        private void RebuildRuleLookup()
        {
            if (ruleLookup == null) return;
            ruleLookup.Clear();
            if (rules == null) return;
            for (int i = 0; i < rules.Length; i++)
            {
                AbilityRule rule = rules[i];
                if (rule == null || ruleLookup.ContainsKey(rule.ability)) continue;
                rule.cooldownSeconds = Mathf.Max(0f, rule.cooldownSeconds);
                rule.energyCost = Mathf.Max(0f, rule.energyCost);
                rule.activeSeconds = Mathf.Max(0f, rule.activeSeconds);
                ruleLookup.Add(rule.ability, rule);
            }
        }
    }
}
