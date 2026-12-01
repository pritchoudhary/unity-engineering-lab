using System;using System.Globalization;using System.Linq;using EngineeringLab.NavigationCost;
class NavigationCostParity {
 static string N(double n)=>double.IsPositiveInfinity(n)?"Infinity":n.ToString("R",CultureInfo.InvariantCulture);
 static void Main(){Console.Error.WriteLine("COST_MODEL_PASS "+CostChecks.Run()+" checks");for(int kind=0;kind<3;kind++)foreach(double weight in new[]{0d,2d,8d})foreach(string movement in new[]{"pedestrian","carrier"})foreach(double threshold in new[]{.1,.5,.9})foreach(bool stress in new[]{false,true}){var o=CostModel.Defaults(kind);o.weight=weight;o.movement=movement;o.threshold=threshold;var r=CostModel.Solve(CostModel.Create(kind,stress),o);Console.WriteLine(string.Join("|",kind,N(weight),movement,N(threshold),stress?"1":"0",N(r.metrics.cost),N(r.referenceMetrics.cost),string.Join(",",r.path),string.Join(",",r.referencePath),string.Join(",",r.field.Select(N)),string.Join(",",r.walkable.Select(v=>v?"1":"0"))));}}
}
