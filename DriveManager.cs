using System;

namespace OOPFinal {
    public class DriveManager {
        private int _timeRemaining;
        private int _yardLine;
        private int _timeoutsLeft;
        public int TimeoutsLeft => _timeoutsLeft;
        public int CurrentDown { get; private set; }
        public int YardsToGo { get; private set; }
        public Team HomeTeam { get; }
        public Team AwayTeam { get; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public bool GameEnded { get; set; }
        public int TimeRemaining { 
            get { return _timeRemaining; } 
            set { 
                if (value < 0) {
                    _timeRemaining = 0;
                } else {
                    _timeRemaining = value;
                    } 
                } 
            }
        public int YardLine { 
            get { return _yardLine; }
            private set { 
                if (value < 0) {
                    _yardLine = 0;
                } else {
                    _yardLine = value;
                }
            }
        }
        public bool ScoredTouchdown { get; set; }
        public DriveManager(Team homeTeam, Team awayTeam) {
            HomeTeam = homeTeam;
            AwayTeam = awayTeam;
            TimeRemaining = 24;
            YardLine = 26;
            _timeoutsLeft = 1;
            CurrentDown = 2;
            YardsToGo = 4;
            HomeScore = 24;
            AwayScore = 26;
            GameEnded = false;
            ScoredTouchdown = false;
            }

        public bool UseTimeout() {
                return UseTimeout("Stopping the clock");
            }

        public bool UseTimeout(string reason) {
            if (_timeoutsLeft > 0) {
                _timeoutsLeft--;
                Console.WriteLine($"Timeout called by {HomeTeam.City}: {reason}! Clock stopped at {TimeRemaining}. Timeouts left: {_timeoutsLeft}.");
                return true;
            }
            return false;
        }

        public void SpikeBall(int secondsCost = 7) {
            TimeRemaining -= secondsCost;
            if (TimeRemaining <= 0) {
                Console.WriteLine("\n>> The clock runs out before the offense could spike the ball! Game over.");
                GameEnded = true;
                return;
            }

            CurrentDown++;
            if (CurrentDown > 4) {
                Console.WriteLine($"\n>> TURNOVER ON DOWNS! The {AwayTeam.Name} takes over possession and kneels for the rest of the time.");
                GameEnded = true;
            } else {
                Console.WriteLine($"\n>> {HomeTeam.City} spikes the ball with {TimeRemaining} seconds left.");
            }
        }

        public void ApplyPlayResult(PlayResult result) {
            TimeRemaining -= result.SecondsUsed;

            if (result.Turnover) {
                Console.WriteLine($"\n>> TURNOVER! The {AwayTeam.Name} takes over possession.");
                GameEnded = true;
                return;
            }

            if (result.FieldGoalGood) {
                HomeScore += 3;
                GameEnded = true;
                return;
            }
            
            if (result.TouchdownScored) {
                ScoredTouchdown = true;
                HomeScore += 6;
                GameEnded = true;
                return;
            }

            YardLine -= result.YardsGained;
            YardsToGo -= result.YardsGained;

        // Check for goal line reach
        if (YardLine <= 0) {
            ScoredTouchdown = true;
            HomeScore += 6;
            GameEnded = true;
            return;
        }

        // Check for First Down
        if (YardsToGo <= 0) {
            Console.WriteLine($"\n>> FIRST DOWN {HomeTeam.Name.ToUpper()}!");
            CurrentDown = 1;
            YardsToGo = Math.Min(10, YardLine);
        } else {
            CurrentDown++;
            if (CurrentDown > 4) {
                Console.WriteLine($"\n>> TURNOVER ON DOWNS! The {AwayTeam.Name} defense holds.");
                GameEnded = true;
                return;
            }
        }

            if (TimeRemaining <= 0) {
                Console.WriteLine("\n>> TRIPLE ZEROES: The clock has expired!");
                GameEnded = true;
            }
        }

        public void displayScoreboard() {
            string ordinal = CurrentDown switch { 1 => "1st", 2 => "2nd", 3 => "3rd", _ => "4th" };
            Console.WriteLine("\n------------------------------------------------------------------");
            Console.WriteLine($" {HomeTeam.Name.ToUpper()}: {HomeScore}  |  {AwayTeam.Name.ToUpper()}: {AwayScore}  |  TIME: 0:{TimeRemaining:D2}  |  TIMEOUTS: {_timeoutsLeft}");
            Console.WriteLine($" BALL ON: {AwayTeam.Abbreviation} {YardLine}-yd line  |  DOWN: {ordinal} & {YardsToGo}");
            Console.WriteLine("------------------------------------------------------------------");
        }
    }
}