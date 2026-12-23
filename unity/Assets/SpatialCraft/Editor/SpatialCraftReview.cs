using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EngineeringLab.SpatialCraft
{
    [InitializeOnLoad]
    public static class SpatialCraftReview
    {
        const string Key="EngineeringLab.SpatialCraftReview";
        static double next;
        static int Phase{get=>SessionState.GetInt(Key+"phase",0);set=>SessionState.SetInt(Key+"phase",value);}
        static int Case{get=>SessionState.GetInt(Key+"case",0);set=>SessionState.SetInt(Key+"case",value);}
        static BindingFlags Any=>BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
        static SpatialCraftReview(){EditorApplication.update+=Update;}
        [MenuItem("Engineering Lab/Spatial Craft/Review both scenes at both sizes")]
        public static void Begin(){if(EditorApplication.isPlaying)throw new Exception("Stop Play before review");SessionState.SetInt(Key,0);Phase=0;Case=0;next=0;}
        [MenuItem("Engineering Lab/Spatial Craft/Stop review")]
        public static void Stop(){SessionState.SetInt(Key,-1);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;}
        [MenuItem("Engineering Lab/Spatial Craft/Full HD Game view")]
        public static void FullHD()=>SetSize(1920,1080);
        [MenuItem("Engineering Lab/Spatial Craft/Compact Game view")]
        public static void Compact()=>SetSize(900,650);
        static void SetSize(int width,int height)
        {
            var asm=typeof(UnityEditor.Editor).Assembly;var sizesType=asm.GetType("UnityEditor.GameViewSizes");
            var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);var sizes=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static|BindingFlags.FlattenHierarchy).GetValue(null);
            var groupType=asm.GetType("UnityEditor.GameViewSizeGroupType");var group=sizesType.GetMethod("GetGroup",Any).Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
            int count=(int)group.GetType().GetMethod("GetTotalCount",Any).Invoke(group,null),index=-1;
            for(int i=0;i<count;i++){var size=group.GetType().GetMethod("GetGameViewSize",Any).Invoke(group,new object[]{i});if((int)size.GetType().GetProperty("width",Any).GetValue(size)==width&&(int)size.GetType().GetProperty("height",Any).GetValue(size)==height){index=i;break;}}
            if(index<0)
            {
                var enumType=asm.GetType("UnityEditor.GameViewSizeType");var sizeType=asm.GetType("UnityEditor.GameViewSize");var ctor=sizeType.GetConstructor(Any,null,new[]{enumType,typeof(int),typeof(int),typeof(string)},null);var value=ctor.Invoke(new object[]{Enum.Parse(enumType,"FixedResolution"),width,height,"SpatialCraft "+width+"×"+height});group.GetType().GetMethod("AddCustomSize",Any).Invoke(group,new[]{value});index=(int)group.GetType().GetMethod("GetTotalCount",Any).Invoke(group,null)-1;
            }
            var game=EditorWindow.GetWindow(asm.GetType("UnityEditor.GameView"));game.maximized=true;game.GetType().GetProperty("selectedSizeIndex",Any).SetValue(game,index);game.Focus();game.Repaint();SpatialCraftEditor.Record("SPATIAL_VIEW_REQUESTED "+width+"x"+height);
        }
        static void Update()
        {
            int run=SessionState.GetInt(Key,-1);if(run<0||EditorApplication.isCompiling||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+1.0;
            try
            {
                if(!EditorApplication.isPlaying)
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode)return;
                    if(Phase==6){run++;SessionState.SetInt(Key,run);Phase=0;}
                    if(run>=4){SessionState.SetInt(Key,-1);FullHD();SpatialCraftEditor.Record("SPATIAL_REVIEW_PASS scenes=2 applications=6 viewports=1920x1080,900x650 scope=Editor_not_owner_visual_acceptance");return;}
                    SetSize(run<2?1920:900,run<2?1080:650);SpatialCraftEditor.Open(run%2);SpatialCraftEditor.Saved();EditorApplication.isPlaying=true;return;
                }
                var lab=UnityEngine.Object.FindAnyObjectByType<SpatialCraftLab>();if(!lab)return;
                if(Phase==0)
                {
                    if(lab.PixelWidth!=(run<2?1920:900)||lab.PixelHeight!=(run<2?1080:650))return;
                    SpatialCraftEditor.Play();Case=0;Phase=1;return;
                }
                if(Phase==1){lab.Select(Case);lab.PreparedFailure();lab.Show(0);Phase=2;return;}
                if(Phase==2){SpatialCraftEditor.Capture();Phase=3;return;}
                if(Phase==3){lab.Repair();lab.Show(1);Phase=4;return;}
                if(Phase==4){SpatialCraftEditor.Capture();Phase=5;return;}
                if(Phase==5){Case++;if(Case<3){Phase=1;return;}Phase=6;EditorApplication.isPlaying=false;}
            }
            catch(Exception e){SessionState.SetInt(Key,-1);Debug.LogException(e);SpatialCraftEditor.Record("SPATIAL_REVIEW_STOP "+e);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;}
        }
    }
}
