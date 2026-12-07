using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.SceneHealth.Editor
{
    public sealed class SceneHealthWindow : EditorWindow
    {
        bool includeInactive=true, reviewInactive=true, selectedSubtree, stale=true;
        FindingSeverity minimum=FindingSeverity.Info;
        HealthReport report, fullReport;
        Vector2 scroll;
        string scannedScene="", error="";
        readonly Dictionary<SceneHealthExample,GameObject> repairTargets=new Dictionary<SceneHealthExample,GameObject>();
        [MenuItem("Tools/Engineering Lab/Scene Health Inspector")]
        public static void Open() { GetWindow<SceneHealthWindow>("Scene Health").minSize=new Vector2(440,420); }
        void OnEnable() { EditorApplication.hierarchyChanged+=MarkStale; Undo.undoRedoPerformed+=MarkStale; Undo.postprocessModifications+=OnModified; EditorSceneManager.activeSceneChangedInEditMode+=OnSceneChanged; }
        void OnDisable() { EditorApplication.hierarchyChanged-=MarkStale; Undo.undoRedoPerformed-=MarkStale; Undo.postprocessModifications-=OnModified; EditorSceneManager.activeSceneChangedInEditMode-=OnSceneChanged; }
        UndoPropertyModification[] OnModified(UndoPropertyModification[] changes) { MarkStale(); return changes; }
        void OnSceneChanged(Scene previous, Scene next) { report=fullReport=null; repairTargets.Clear(); MarkStale(); }
        void OnSelectionChange() { if(selectedSubtree)MarkStale(); }
        void MarkStale() { stale=true; Repaint(); }
        void Scan()
        {
            try
            {
                var scene=SceneManager.GetActiveScene();
                var root=selectedSubtree?Selection.activeGameObject:null;
                if(selectedSubtree && root==null)throw new System.InvalidOperationException("Select a scene object for subtree scanning.");
                report=SceneHealthScanner.Scan(scene,root,includeInactive,reviewInactive);
                fullReport=SceneHealthScanner.Scan(scene);scannedScene=scene.name;stale=false;error="";
            }
            catch(System.Exception e){error=e.Message;report=null;fullReport=null;}
        }
        void OnGUI()
        {
            if (GUILayout.Button("Open demonstration scene")) EngineeringLab.Demonstrations.Editor.DemonstrationScenes.Open("SceneHealth");
            EditorGUILayout.LabelField("Scene Health Inspector",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Scan → inspect the object → choose the intended dependency → repair → scan again. Scanning is read-only. The example dependency repair is explicit and undoable; unknown fields and missing scripts require investigation in the Inspector.",MessageType.Info);
            EditorGUI.BeginChangeCheck();
            selectedSubtree=EditorGUILayout.Toggle("Selected subtree only",selectedSubtree);
            includeInactive=EditorGUILayout.Toggle("Include inactive objects",includeInactive);
            reviewInactive=EditorGUILayout.Toggle("Report inactive information",reviewInactive);
            if(EditorGUI.EndChangeCheck())stale=true;
            minimum=(FindingSeverity)EditorGUILayout.EnumPopup("Minimum severity",minimum);
            if(GUILayout.Button("Scan active scene"))Scan();
            if(!string.IsNullOrEmpty(error))EditorGUILayout.HelpBox(error,MessageType.Error);
            if(report==null)return;
            if(stale)EditorGUILayout.HelpBox("Fields, settings, selection or hierarchy changed. Re-scan before applying a repair. Direct script edits may not emit an Undo notification; always scan after external changes.",MessageType.Warning);
            int visible=report.Findings.Count(f=>f.Severity>=minimum);
            EditorGUILayout.LabelField(scannedScene+": "+report.Scanned+" / "+report.Scoped+" scoped objects scanned");
            EditorGUILayout.LabelField(report.ExcludedInactive+" excluded as inactive; "+visible+" visible findings; "+(report.Findings.Count-visible)+" hidden by severity");
            EditorGUILayout.LabelField("Full-scene snapshot: "+fullReport.Findings.Count(f=>f.Severity==FindingSeverity.Error)+" errors; "+fullReport.Findings.Count(f=>f.Rule=="scan-incomplete")+" incomplete component scans");
            scroll=EditorGUILayout.BeginScrollView(scroll);
            foreach(var finding in report.Findings.Where(f=>f.Severity>=minimum))
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(finding.Severity+" / "+finding.Rule,EditorStyles.boldLabel);
                EditorGUILayout.LabelField(finding.Owner!=null?SceneHealthScanner.Path(finding.Owner):"Object no longer exists",EditorStyles.wordWrappedLabel);
                if(!string.IsNullOrEmpty(finding.Property))EditorGUILayout.LabelField("Field: "+finding.Property);
                EditorGUILayout.LabelField(finding.Evidence,EditorStyles.wordWrappedLabel);
                using(new EditorGUI.DisabledScope(finding.Owner==null))
                    if(GUILayout.Button("Inspect this object in scene")){Selection.activeGameObject=finding.Owner;EditorGUIUtility.PingObject(finding.Owner);SceneView.lastActiveSceneView?.FrameSelected();}
                if(finding.Component is SceneHealthExample && finding.Rule=="required-reference" && finding.Property==nameof(SceneHealthExample.RequiredTarget))
                {
                    var example=(SceneHealthExample)finding.Component;
                    repairTargets.TryGetValue(example,out var repairTarget);
                    EditorGUILayout.LabelField("Choose the dependency this object actually needs. Inactive targets are allowed; repairing a reference does not enable the pool.",EditorStyles.wordWrappedLabel);
                    repairTarget=(GameObject)EditorGUILayout.ObjectField("Intended scene target",repairTarget,typeof(GameObject),true);
                    repairTargets[example]=repairTarget;
                    using(new EditorGUI.DisabledScope(stale || !SceneHealthRepairs.CanAssign(finding,repairTarget)))
                    {
                        if(GUILayout.Button("Assign chosen dependency (Undo supported)"))
                        {
                            try { SceneHealthRepairs.Assign(finding,repairTarget); MarkStale(); }
                            catch(System.Exception e) { error=e.Message; }
                        }
                    }
                }
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();
        }
    }
}
