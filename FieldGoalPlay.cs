using System;

namespace OOPFinal {
    public class FieldGoalPlay : Play {

        private int _yardLine;
        private static Random _rng = new Random();
        public FieldGoalPlay(int CurrentYardLine, Team offense) : base("Field Goal Unit", offense) {
            _yardLine = CurrentYardLine;
        }

        // ExecutePlay
        public override PlayResult ExecutePlay(string defensiveCoverage) {
            int kickDistance = _yardLine + 17; // Snap + End zone distance
            PlayResult result = new PlayResult(0, 4, true, "");

            broadcastMsg("The field goal unit is on the field.");
            broadcastMsg($"Here comes {Offense.Kicker}, lining up for a {kickDistance}-yard attempt.");
            broadcastMsg("The defense loads the line trying to time up the leap");
            broadcastMsg("And the snap");
            dramaticPause();
            broadcastMsg("The ball is in the air!");
            dramaticPause();

        // RNG
        int makePercentage = (kickDistance <= 40) ? 95 : 85;
        int roll = _rng.Next(1, 101);

        if (roll <= makePercentage) {
        // 1. Successful field goal.
            result.FieldGoalGood = true;
            result.Description = $"IT IS GOOD!";

        } else {
        // 2. Missed field goal.
            result.FieldGoalGood = false;
            result.Turnover = true;
            result.Description = $"NO GOOD!"; //Have a built in randomizer so it can say whether the field goal was blocked by defense or missed via wide left/right or a doink.
 
            }

            broadcastMsg(result.Description);
            return result;
        }
    }
}