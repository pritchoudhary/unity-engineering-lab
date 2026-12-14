using System;
using UnityEngine;
using Unity.Profiling;
namespace EngineeringLab.Geometry
{
 public static class GeometryEvidence {public static void Record(string message){Debug.Log(message);string folder=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../validation/native-geometry-five-2026-12-14"));System.IO.Directory.CreateDirectory(folder);System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"engine-results.txt"),message+"\n");}}
 public sealed class GeometryProfile:MonoBehaviour
 {
  ProfilerRecorder main,gc;int frames;long sum,alloc,peak;int kind;
  public static void Begin(){var lab=UnityEngine.Object.FindAnyObjectByType<GeometryLab>();if(!Application.isPlaying||!lab)throw new Exception("Enter a geometry scene in Play");if(UnityEngine.Object.FindAnyObjectByType<GeometryProfile>())throw new Exception("Profile already active");var p=lab.gameObject.AddComponent<GeometryProfile>();p.kind=lab.kind;}
  void OnEnable(){main=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1);}
  void Update(){if(frames++<5)return;long a=gc.LastValue;sum+=main.LastValue;alloc+=a;peak=Math.Max(peak,a);if(frames==185){GeometryEvidence.Record("GEOMETRY_PROFILE kind="+kind+" frames=180 valid="+(main.Valid&&gc.Valid)+" editor_global_main_mean_ms="+(sum/180.0/1e6).ToString("F4")+" gc_mean_bytes="+(alloc/180.0).ToString("F1")+" gc_peak_bytes="+peak);Destroy(this);}}
  void OnDisable(){main.Dispose();gc.Dispose();}
 }
}
