using System;

namespace OOPFinal {
    public class RunPlay : Play {
        private static Random _rng = new Random();
        private int _yardLine;
        public RunPlay(Team offense, int yardLine = 26) : base("Inside/Outside Zone Run", offense) {
            _yardLine = yardLine;
        }

        public override PlayResult ExecutePlay(string defensiveCoverage) {

            // ExecutePlay
            broadcastMsg("The offense lines up in a single-back formation.");
            broadcastMsg($"{Offense.QB} takes the snap.");
            dramaticPause();
            broadcastMsg($"{Offense.RB} takes the handoff, looking for the cutback lane...");
            dramaticPause();
            // RNG
            int roll = _rng.Next(1, 101);

            // 1. Rare disaster: fumble.
            if (roll <= 4) {
                broadcastMsg($"{Offense.RB} runs through");
                broadcastMsg("AND THE BALL IS LOOSE!");
                dramaticPause();
                broadcastMsg("THE DEFENSE RECOVERS THE BALL!");

                PlayResult fumbleResult = new PlayResult(0, 5, true, "Fumble! The defense recovers the ball.");
                fumbleResult.Turnover = true;
                return fumbleResult;
            }
            // 2. Defense runs a blitz. Minimal yardage gain.
            if (defensiveCoverage == "All-Out Blitz") {
                int yards = _rng.Next(-3, 2);
                int seconds = _rng.Next(5, 7);
                broadcastMsg("The defense ran a blitz and read the offense.");
                broadcastMsg($"{Offense.RB} gains {yards} yards in {seconds} seconds.");
                return new PlayResult(yards, seconds, false, $"Run stuffed by the blitz ({yards} yards). Tackled in-bounds, the time continues to run.");
            } else
            // 3. Successful run into the end zone.
            {
                if (roll >= 92) {
                    broadcastMsg($"HE SHEDS A TACKLE! {Offense.RB} finds daylight!");
                    dramaticPause();
                    if (_yardLine > 10) {
                        broadcastMsg("HE'S AT THE 10...");
                    }
                    dramaticPause();
                    if (_yardLine > 5) {
                        broadcastMsg("THE 5... ");
                    }
                    dramaticPause();
                    broadcastMsg($"TOUCHDOWN {Offense.Name.ToUpper()}!");

                    PlayResult tdResult = new PlayResult(30, 6, true, "Breakaway rush for a TOUCHDOWN!");
                    tdResult.TouchdownScored = true;
                    return tdResult;
                } else {
                    // 4. Standard run with moderate yardage gain.

                    int yards = _rng.Next(6, 12);
                    int seconds = _rng.Next(6, 8);

                    broadcastMsg($"Great vision! With the secondary backed off, {Offense.RB} hits the gap!");
                    dramaticPause();
                    broadcastMsg($"{Offense.RB} lowers his shoulder and churns forward for a solid {yards}-yard gain!");

                    return new PlayResult(yards, seconds, false, $"Solid {yards}-yard run. Tackled in-bounds; clock keeps rolling.");
                }
            }
        }
    }
}