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
            int makeType = _rng.Next(1, 13);
            result.Description = makeType switch {
                1 => "DOINK! It hits the left upright and bounces IN! IT IS GOOD!",
                2 => "DOINK! It hits the right upright and bounces IN! IT IS GOOD!",
                3 => "DOINK! It clangs off the crossbar at the bottom and bounces OVER! IT IS GOOD!",
                _ => "Straight down the middle! IT IS GOOD!"};

        } else {

        // 2. Missed field goal.
            result.FieldGoalGood = false;
            result.Turnover = true;

            int missType = _rng.Next(1, 5); 
            result.Description = missType switch {
                1 => "NO GOOD! He hooks it wide left!",
                2 => "NO GOOD! It pushes wide right!",
                3 => "DOINK! It hits the upright and bounces out! NO GOOD!",
                _ => "BLOCKED! The defense breaks through the line and swats it down! NO GOOD!"};
            }
            broadcastMsg(result.Description);
            return result;
        }
    }
}