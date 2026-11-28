using System.Text;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Citygame.World;

namespace Citygame.Editor
{
    /// <summary>
    /// Audits character models already imported into the Unity project.
    /// This tool reports import configuration; it does not force Humanoid
    /// on models whose bone hierarchy may not support it.
    /// </summary>
    public static class CitygameCharacterRigAudit
    {
        [MenuItem("Citygame/Characters/Audit Imported Character Rigs")]
        public static void AuditImportedCharacterRigs()
        {
            string[] paths = AssetDatabase.GetAllAssetPaths();
            StringBuilder report = new StringBuilder();
            int models = 0;
            int ready = 0;

            for (int i = 0; i < paths.Length; i++)
            {
                ModelImporter importer = AssetImporter.GetAtPath(paths[i]) as ModelImporter;
                if (importer == null) continue;

                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);
                if (model == null) continue;

                Animator animator = model.GetComponentInChildren<Animator>(true);
                SkinnedMeshRenderer[] skins = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(paths[i])
                    .OfType<AnimationClip>().ToArray();

                bool skeleton = false;
                for (int s = 0; s < skins.Length; s++)
                {
                    if (skins[s] != null && skins[s].sharedMesh != null &&
                        skins[s].bones != null && skins[s].bones.Length > 0)
                    {
                        skeleton = true;
                        break;
                    }
                }

                Avatar avatar = animator != null ? animator.avatar : null;
                bool validAvatar = avatar != null && avatar.isValid;
                bool hasController = animator != null && animator.runtimeAnimatorController != null;
                bool readyForHumanoid = importer.animationType == ModelImporterAnimationType.Human &&
                    skeleton && validAvatar && avatar.isHuman && hasController && clips.Length > 0;

                models++;
                if (readyForHumanoid) ready++;

                report.AppendLine(paths[i]);
                report.AppendLine("  Rig import: " + importer.animationType +
                    " | importAnimation: " + importer.importAnimation);
                report.AppendLine("  Skinned meshes: " + skins.Length +
                    " | weighted skeleton found: " + skeleton);
                report.AppendLine("  Avatar valid: " + validAvatar +
                    " | humanoid: " + (validAvatar && avatar.isHuman));
                report.AppendLine("  Animator Controller: " + hasController +
                    " | imported clips: " + clips.Length);
                report.AppendLine("  Humanoid-ready: " + readyForHumanoid);
                if (!readyForHumanoid)
                    report.AppendLine("  Action: inspect bone mapping/weights, set the appropriate rig type, " +
                        "create or assign a compatible Avatar and controller, then audit again.");
            }

            report.Insert(0, "Citygame character rig audit: " + models +
                " imported model assets, " + ready + " humanoid-ready.\n" +
                "No import settings were changed automatically.\n\n");

            Debug.Log(report.ToString());
            EditorUtility.DisplayDialog("Citygame Character Rig Audit",
                "Scanned " + models + " imported model assets. " + ready +
                " passed the basic Humanoid readiness checks. Full details are in the Console.",
                "OK");
        }
    }
}
