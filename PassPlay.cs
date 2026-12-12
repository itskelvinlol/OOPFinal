using System;

namespace OOPFinal {
    public class PassPlay : Play {
        public PassPlay(Team offense, int yardLine = 26) : base("Boundary / End Zone Pass", offense) {
            _yardLine = yardLine;
        }
        private static Random _rng = new Random();
        private int _yardLine;
        // ExecutePlay 
        public override PlayResult ExecutePlay(string defensiveCoverage) {

        // Generic broadcast messages before the RNG
            broadcastMsg("Five seconds left on the play clock.");
            broadcastMsg($"{Offense.QB} takes the snap.", 2200); // Dramatic pause before the play unfolds

            int roll = _rng.Next(1, 101);

        // RNG
        
        // 1. Defense runs blitz. Gets sacked.
            if (defensiveCoverage == "All-Out Blitz") {
                if (roll <= 20) {
                    int yardsLost = _rng.Next(8, 13);
                    broadcastMsg("BLITZ COMING FREE OFF THE EDGE!");
                    broadcastMsg($"SACK! {Offense.QB} is down! Brought down for a loss of {yardsLost} yards.");
                    return new PlayResult(-yardsLost, 5, false, "Quarterback sacked with the blitz in-bounds."); 
                
                } else if (roll <= 30) {
                    // 2. Blitz, QB throws under pressure. Gets picked off.
                    broadcastMsg($"{Offense.QB.ToUpper()} THROWS UNDER DURESS!");
                    broadcastMsg("PICKED OFF! The defense intercepts the pass.");
                    PlayResult pickResult = new PlayResult(0, 5, true, "Interception by the defense.");
                    pickResult.Turnover = true;
                    return pickResult;

                } else if (roll <= 85) {
                    // 3. Successful pass into the end zone.
                    broadcastMsg("In the pocket.");
                    broadcastMsg($"And {Offense.QB} throws");
                    dramaticPause();
                    broadcastMsg($"{Offense.WR1.ToUpper()} CATCHES THE PASS IN THE END ZONE! TOUCHDOWN!");
                    PlayResult tdResult = new PlayResult(_yardLine, 5, true, "Touchdown by the offense.");
                    tdResult.TouchdownScored = true;
                    return tdResult;

                } else {

                    // 4. Standard pass with moderate yardage gain.
                    int yards = _rng.Next(14, 22);
                    broadcastMsg($"{Offense.QB} beats the blitz with a laser to the sideline!");
                    broadcastMsg($"Caught by {Offense.WR2}! Gains {yards} yards and runs out of bounds to stop the clock.");
                    return new PlayResult(yards, 5, true, $"Completed pass for {yards} yards. Receiver runs out of bounds to stop the clock."); 
                }
            } else {

        // 5. Everything else       

                if (roll <= 45) {
                    broadcastMsg($"{Offense.QB} fires towards the sideline");
                    dramaticPause();
                    broadcastMsg("Swatted by the cornerback! Incomplete!");
                    return new PlayResult(0, 4, true, "Incomplete pass. The clock stops");

                } else if (roll <= 55) {
                    broadcastMsg($"{Offense.QB} tries to force it into triple coverage");
                    dramaticPause();
                    broadcastMsg("PICKED OFF! Defensive back jumps the route and it was intercepted!");
                    PlayResult pickResult = new PlayResult(0, 4, true, "Intercepted by the defense.");
                    pickResult.Turnover = true;
                    return pickResult;

                } else {

                    int yards = _rng.Next(4, 9);
                    broadcastMsg($"{Offense.WR1} and {Offense.WR2} are covered tight by the defense.");
                    dramaticPause();
                    broadcastMsg("He throws a quick slant to the middle.");
                    broadcastMsg($"Caught! By {Offense.TE} and immediately is down in-bounds! Gains {yards} yards.");
                    broadcastMsg("The clock is ticking!");

                    return new PlayResult(yards, 6, false, $"Completed pass for {yards} yards.");
                }
            }
        }
    }
}