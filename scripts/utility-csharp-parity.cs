using System;
using System.Globalization;
using EngineeringLab.UtilityAI;

// Reproduce the checked-in pure-model fixture. This does not launch a Unity player.
class UtilityParity
{
    static string Number(double value) { return value.ToString("R", CultureInfo.InvariantCulture); }
    static void Main()
    {
        Console.Error.WriteLine("UTILITY_MODEL_PASS " + UtilityChecks.Run() + " checks");
        for (int kind = 0; kind < 3; kind++)
        foreach (double bias in new[] { .5, 1, 2 })
        foreach (double margin in new[] { 0, .15, .5 })
        {
            var frames = UtilityModel.Simulate(kind, null, bias, margin).frames;
            for (int frame = 0; frame < frames.Length; frame++)
            {
                var decision = frames[frame];
                Console.Write(kind + "|" + Number(bias) + "|" + Number(margin) + "|" + frame
                    + "|" + decision.selected + "|" + decision.best + "|" + decision.retained + "|" + Number(decision.gap));
                foreach (var row in decision.rows)
                    Console.Write("|" + Number(row.score) + "|" + row.eligible);
                Console.WriteLine();
            }
        }
    }
}
