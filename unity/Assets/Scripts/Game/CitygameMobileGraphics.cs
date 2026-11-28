using UnityEngine;

namespace Citygame.Game
{
    /// <summary>
    /// Runtime graphics profiles tuned for Android devices. The selected profile
    /// is persisted locally and can be changed from the phone Settings app or HUD.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CitygameMobileGraphics : MonoBehaviour
    {
        public enum Profile { Quality, Balanced, Performance }

        private const string PreferenceKey = "citygame.graphicsProfile";
        private Profile profile;
        private bool panelOpen;

        public string CurrentProfileName => profile.ToString();
        public int TargetFrameRate => profile == Profile.Quality ? 60 : profile == Profile.Balanced ? 45 : 30;

        private void Awake()
        {
            int saved = PlayerPrefs.GetInt(PreferenceKey, (int)ChooseDefaultProfile());
            profile = (Profile)Mathf.Clamp(saved, 0, 2);
            ApplyProfile();
        }

        private Profile ChooseDefaultProfile()
        {
            // Start conservatively on low-memory Android devices; players can raise it.
            if (SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize <= 3000)
                return Profile.Performance;
            if (SystemInfo.graphicsMemorySize > 0 && SystemInfo.graphicsMemorySize <= 1024)
                return Profile.Balanced;
            return Profile.Quality;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G))
                panelOpen = !panelOpen;
        }

        public void CycleProfile()
        {
            profile = (Profile)(((int)profile + 1) % 3);
            PlayerPrefs.SetInt(PreferenceKey, (int)profile);
            PlayerPrefs.Save();
            ApplyProfile();
        }

        public void SetProfile(Profile next)
        {
            // Reject invalid enum values so corrupted preferences or external callers
            // cannot leave the graphics controller in an undefined state.
            profile = (Profile)Mathf.Clamp((int)next, 0, 2);
            PlayerPrefs.SetInt(PreferenceKey, (int)profile);
            PlayerPrefs.Save();
            ApplyProfile();
        }

        private static int SafeQualityLevel(int preferredIndex)
        {
            int available = QualitySettings.names != null ? QualitySettings.names.Length : 0;
            return available > 0 ? Mathf.Clamp(preferredIndex, 0, available - 1) : -1;
        }

        private static void ApplyQualityLevel(int preferredIndex)
        {
            int level = SafeQualityLevel(preferredIndex);
            if (level >= 0) QualitySettings.SetQualityLevel(level, true);
        }

        private void OnGUI()
        {
            int oldSize = GUI.skin.button.fontSize;
            GUI.skin.button.fontSize = Mathf.Clamp(Screen.width / 64, 12, 18);
            float width = Mathf.Clamp(Screen.width * 0.22f, 100f, 158f);
            float height = Mathf.Clamp(Screen.height * 0.045f, 34f, 48f);
            Rect toggle = new Rect(Screen.width - width - 12f, Screen.height * 0.36f, width, height);
            if (GUI.Button(toggle, "GFX · " + profile.ToString().ToUpperInvariant()))
                panelOpen = !panelOpen;

            if (panelOpen)
            {
                float panelWidth = Mathf.Min(278f, Screen.width - 24f);
                float panelHeight = 190f;
                Rect panel = new Rect(Screen.width - panelWidth - 12f, toggle.y + height + 6f, panelWidth, panelHeight);
                GUI.Box(panel, "CITYGAME DISPLAY");
                string[] labels =
                {
                    "QUALITY · 60 FPS target",
                    "BALANCED · 45 FPS target",
                    "PERFORMANCE · 30 FPS target"
                };
                for (int i = 0; i < labels.Length; i++)
                {
                    Rect row = new Rect(panel.x + 8f, panel.y + 32f + i * 42f, panel.width - 16f, 36f);
                    GUI.enabled = (int)profile != i;
                    if (GUI.Button(row, labels[i]))
                        SetProfile((Profile)i);
                }
                GUI.enabled = true;
                if (GUI.Button(new Rect(panel.x + 8f, panel.yMax - 34f, panel.width - 16f, 28f), "CLOSE"))
                    panelOpen = false;
            }

            GUI.skin.button.fontSize = oldSize;
        }

        private void ApplyProfile()
        {
            QualitySettings.vSyncCount = 0;
            QualitySettings.streamingMipmapsActive = true;
            // Keep the game responsive on mobile while avoiding background battery use.
            Application.runInBackground = false;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            switch (profile)
            {
                case Profile.Quality:
                    ApplyQualityLevel(5);
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowResolution = ShadowResolution.High;
                    QualitySettings.shadowDistance = 65f;
                    QualitySettings.antiAliasing = 4;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                    QualitySettings.lodBias = 1.5f;
                    QualitySettings.maximumLODLevel = 0;
                    Application.targetFrameRate = 60;
                    break;

                case Profile.Balanced:
                    ApplyQualityLevel(3);
                    QualitySettings.shadows = ShadowQuality.HardOnly;
                    QualitySettings.shadowResolution = ShadowResolution.Medium;
                    QualitySettings.shadowDistance = 38f;
                    QualitySettings.antiAliasing = 2;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                    QualitySettings.lodBias = 1.1f;
                    QualitySettings.maximumLODLevel = 0;
                    Application.targetFrameRate = 45;
                    break;

                default:
                    ApplyQualityLevel(1);
                    QualitySettings.shadows = ShadowQuality.Disable;
                    QualitySettings.shadowDistance = 0f;
                    QualitySettings.antiAliasing = 0;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                    QualitySettings.lodBias = 0.7f;
                    QualitySettings.maximumLODLevel = 1;
                    Application.targetFrameRate = 30;
                    break;
            }
        }
    }
}
