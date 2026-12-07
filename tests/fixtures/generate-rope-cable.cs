using System;
using System.Globalization;
using EngineeringLab.RopeCable;
class RopeParity {
 static void Main(string[] args){CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;if(args.Length>0){Console.WriteLine("ROPE_MODEL_PASS "+RopeChecks.Run());return;}
  for(int k=0;k<3;k++)foreach(int passes in new[]{1,8,24})foreach(bool kick in new[]{false,true}){var s=RopeModel.Create(k,passes,1.12,3,true);if(kick)RopeModel.Kick(s);RopeModel.Step(s,480);var m=RopeModel.Measure(s);Console.Write(k+" "+passes+" "+(kick?1:0)+" "+m.residual.ToString("R")+" "+m.clearance.ToString("R"));foreach(var p in s.nodes)Console.Write(" "+p.x.ToString("R")+" "+p.y.ToString("R"));Console.WriteLine();}
 }
}
