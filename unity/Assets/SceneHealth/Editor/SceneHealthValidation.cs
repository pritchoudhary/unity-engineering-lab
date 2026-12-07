using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.SceneHealth.Editor
{
    public static class SceneHealthValidation
    {
        static int checks;
        static void Check(bool ok,string label){if(!ok)throw new Exception("SCENE_HEALTH_FAILED: "+label);checks++;Debug.Log("PASS: "+label);}
        [MenuItem("Tools/Engineering Lab/Validate Scene Health")]
        public static void Run()
        {
            checks=0;var scene=EditorSceneManager.NewPreviewScene();
            try
            {
                var root=new GameObject("Validation root");SceneManager.MoveGameObjectToScene(root,scene);
                var player=new GameObject("Player");SceneManager.MoveGameObjectToScene(player,scene);player.transform.SetParent(root.transform);
                var example=player.AddComponent<SceneHealthExample>();
                var first=SceneHealthScanner.Scan(scene);
                Check(first.Findings.Count(f=>f.Rule=="required-reference")==1,"annotated missing reference detected");
                Check(first.Findings.All(f=>f.Property!="OptionalTarget"),"optional null not reported");
                example.RequiredTarget=root;
                Check(SceneHealthScanner.Scan(scene,player).Findings.Count==0,"reference outside subtree resolves normally");
                example.RequiredTarget=null;root.SetActive(false);
                var hidden=SceneHealthScanner.Scan(scene,null,false);
                Check(hidden.Scanned==0 && hidden.ExcludedInactive==2,"inactive descendants excluded with coverage");
                var full=SceneHealthScanner.Scan(scene);
                Check(full.Findings.Count(f=>f.Rule=="inactive-object")==2,"inherited inactive state reported");
                Check(full.Findings.Count(f=>f.Rule=="required-reference")==1,"required dependency still checked on inactive child");
                Check(SceneHealthScanner.Scan(scene,null,true,false).Findings.Count==1,"inactive reporting independent of scanning");
                Check(!root.activeSelf && example.RequiredTarget==null,"scan leaves object state unchanged");
                example.RequiredTarget=root;
                Check(SceneHealthScanner.Scan(scene).Findings.All(f=>f.Severity!=FindingSeverity.Error),"intentional repair removes error without enabling pool");
                Check(SceneHealthScanner.Scan(scene,player,false).ExcludedInactive==1,"subtree inherits inactive parent outside scope");
                var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SceneHealth/Fixtures/MissingScript.prefab");
                Check(asset!=null,"missing-script fixture imports");
                var migration=(GameObject)PrefabUtility.InstantiatePrefab(asset,scene);
                var migrationReport=SceneHealthScanner.Scan(scene,migration);
                Check(migrationReport.Findings.Count(f=>f.Rule=="missing-script")==1,"real missing-script slot detected");
                Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(migration)==1,"read-only scan preserves missing slot");
                example.RequiredTarget=null;
                var dependency=SceneHealthScanner.Scan(scene,player).Findings.Single(f=>f.Rule=="required-reference");
                Check(!SceneHealthRepairs.CanAssign(dependency,null),"repair needs an explicit target");
                Check(SceneHealthRepairs.CanAssign(dependency,root),"inactive same-scene dependency can be repaired");
                SceneHealthRepairs.Assign(dependency,root);
                Check(example.RequiredTarget==root && !root.activeSelf,"repair assigns actual field without enabling pool");
                Check(SceneHealthScanner.Scan(scene,player).Findings.All(f=>f.Rule!="required-reference"),"repair evidence comes from a new scan");
                Check(!SceneHealthRepairs.CanAssign(dependency,player),"old finding cannot overwrite a repaired reference");
                example.RequiredTarget=null;
                var fake=new HealthFinding{Owner=player,Component=example,Rule="required-reference",Property="OptionalTarget"};
                Check(!SceneHealthRepairs.CanAssign(fake,root),"repair does not infer optional fields");
                fake.Property=nameof(SceneHealthExample.RequiredTarget);fake.Rule="missing-script";
                Check(!SceneHealthRepairs.CanAssign(fake,root),"missing-script data never removed by dependency repair");
                fake.Rule="required-reference";fake.Owner=root;
                Check(!SceneHealthRepairs.CanAssign(fake,root),"mismatched finding owner rejected");
                var foreign=EditorSceneManager.NewPreviewScene();
                try
                {
                    var other=new GameObject("Other scene target");SceneManager.MoveGameObjectToScene(other,foreign);
                    Check(!SceneHealthRepairs.CanAssign(dependency,other),"cross-scene target rejected");
                }
                finally { EditorSceneManager.ClosePreviewScene(foreign); }
                Debug.Log("SCENE_HEALTH_VALIDATION_PASSED: "+checks+" checks. Stale-identity asset reference detection remains best-effort, not exhaustive.");
            }
            finally{EditorSceneManager.ClosePreviewScene(scene);}
        }
        [MenuItem("Tools/Engineering Lab/Create Scene Health Practice Scene")]
        public static void CreatePracticeScene()
        {
            // Additive, unsaved scene: does not replace or save the user's existing scenes.
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            var dependency=new GameObject("Dependency handoff - assign RequiredTarget");SceneManager.MoveGameObjectToScene(dependency,scene);dependency.AddComponent<SceneHealthExample>();
            var pool=new GameObject("Intentional inactive pool");SceneManager.MoveGameObjectToScene(pool,scene);
            var child=new GameObject("Pooled enemy - missing route");SceneManager.MoveGameObjectToScene(child,scene);child.transform.SetParent(pool.transform);child.AddComponent<SceneHealthExample>();pool.SetActive(false);
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SceneHealth/Fixtures/MissingScript.prefab");
            if(asset!=null)PrefabUtility.InstantiatePrefab(asset,scene);
            SceneManager.SetActiveScene(scene);Selection.activeGameObject=dependency;SceneHealthWindow.Open();
        }
    }
}
