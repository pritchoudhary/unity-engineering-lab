using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EngineeringLab.SceneHealth.Editor
{
    // Explicit, bounded example repair. Scanning itself remains read-only.
    // Unknown serialized fields and missing-script data require manual investigation.
    public static class SceneHealthRepairs
    {
        public static bool CanAssign(HealthFinding finding, GameObject target)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || finding == null || !target || !finding.Owner) return false;
            var example = finding.Component as SceneHealthExample;
            return example && example.gameObject == finding.Owner
                && finding.Rule == "required-reference" && finding.Property == nameof(SceneHealthExample.RequiredTarget)
                && !example.RequiredTarget && finding.Owner.scene.IsValid() && finding.Owner.scene.isLoaded
                && !EditorUtility.IsPersistent(target) && target.scene == finding.Owner.scene;
        }

        public static void Assign(HealthFinding finding, GameObject target)
        {
            if (!CanAssign(finding, target)) throw new InvalidOperationException("Re-scan an unassigned example dependency and choose a target in the same loaded scene. Repair only in Edit mode.");
            var example = (SceneHealthExample)finding.Component;
            Undo.RecordObject(example, "Assign Scene Health example dependency");
            example.RequiredTarget = target;
            if (PrefabUtility.IsPartOfPrefabInstance(example)) PrefabUtility.RecordPrefabInstancePropertyModifications(example);
            EditorUtility.SetDirty(example);
            EditorSceneManager.MarkSceneDirty(example.gameObject.scene);
        }
    }
}
