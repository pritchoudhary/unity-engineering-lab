using System;
using EngineeringLab.StateMachines;
class StateMachineCheck {
 static void Main(){int n=StateMachineChecks.Run();Console.Error.WriteLine("STATE_MACHINE_MODEL_PASS "+n+" checks");Console.Write("[");bool first=true;for(int k=0;k<3;k++)foreach(double t in new[]{.25,.5,1.5,3,4}){var s=new StateMachineModel(k);StateMachineModel.Stress(s,t);if(!first)Console.Write(",");first=false;Console.Write("{\"kind\":"+k+",\"timing\":"+t.ToString(System.Globalization.CultureInfo.InvariantCulture)+",\"state\":\""+s.state+"\",\"transitions\":"+s.transitions+",\"rejected\":"+s.rejected+",\"shots\":"+s.shots+"}");}Console.WriteLine("]");}
}
