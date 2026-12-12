using System;
using System.Collections.Generic;
using System.Reflection;

namespace OOPFinal {
    public class TestRandom : Random {
        private readonly Queue<int> _rolls;

        public TestRandom(params int[] rolls) {
            _rolls = new Queue<int>(rolls);
        }

        public override int Next(int minValue, int maxValue) {
            return _rolls.Count > 0 ? _rolls.Dequeue() : minValue;
        }
    }

    public static class TestKit {
        private static int _passed = 0;
        private static int _failed = 0;
        private static int _testNumber = 0;

        public static void RunAllTests() {
            _passed = 0;
            _failed = 0;
            _testNumber = 0;

            List<Team> teams = Team.GetAllTeams();
            Team home = teams[0];
            Team away = teams[1];

            Console.WriteLine("\n==================================================================");
            Console.WriteLine("                    RUNNING AUTOMATED TEST KIT                    ");
            Console.WriteLine("==================================================================");

            // --- 1. PASS PLAY (VS ALL-OUT BLITZ) ---
            Section("1. PASS PLAY (VS ALL-OUT BLITZ)");

            StartTest("Pass (Blitz): Sack (-10 yds, clock running)");
            SetRng(typeof(PassPlay), 15, 10);
            var passSack = new PassPlay(home).ExecutePlay("All-Out Blitz");
            Verify("Pass (Blitz): Sack (-10 yds, clock running)",
                passSack.YardsGained == -10 && !passSack.ClockStopped && passSack.SecondsUsed == 5);

            StartTest("Pass (Blitz): Interception");
            SetRng(typeof(PassPlay), 25);
            var passBlitzPick = new PassPlay(home).ExecutePlay("All-Out Blitz");
            Verify("Pass (Blitz): Interception",
                passBlitzPick.Turnover && passBlitzPick.ClockStopped);

            StartTest("Pass (Blitz): End-zone Touchdown");
            SetRng(typeof(PassPlay), 50);
            var passBlitzTd = new PassPlay(home).ExecutePlay("All-Out Blitz");
            Verify("Pass (Blitz): End-zone Touchdown",
                passBlitzTd.TouchdownScored && passBlitzTd.ClockStopped);

            StartTest("Pass (Blitz): Sideline completion out-of-bounds (+18 yds)");
            SetRng(typeof(PassPlay), 90, 18);
            var passSideline = new PassPlay(home).ExecutePlay("All-Out Blitz");
            Verify("Pass (Blitz): Sideline completion out-of-bounds (+18 yds)",
                passSideline.YardsGained == 18 && passSideline.ClockStopped);

            // --- 2. PASS PLAY (VS PREVENT) ---
            Section("2. PASS PLAY (VS PREVENT PASS COVERAGE)");

            StartTest("Pass (Prevent): Incomplete pass (clock stopped)");
            SetRng(typeof(PassPlay), 30);
            var passInc = new PassPlay(home).ExecutePlay("Prevent Pass Coverage");
            Verify("Pass (Prevent): Incomplete pass (clock stopped)",
                passInc.YardsGained == 0 && passInc.ClockStopped && !passInc.Turnover);

            StartTest("Pass (Prevent): Triple-coverage Interception");
            SetRng(typeof(PassPlay), 50);
            var passPreventPick = new PassPlay(home).ExecutePlay("Prevent Pass Coverage");
            Verify("Pass (Prevent): Triple-coverage Interception",
                passPreventPick.Turnover && passPreventPick.ClockStopped);

            StartTest("Pass (Prevent): Quick slant in-bounds (+6 yds, clock running)");
            SetRng(typeof(PassPlay), 75, 6);
            var passSlant = new PassPlay(home).ExecutePlay("Prevent Pass Coverage");
            Verify("Pass (Prevent): Quick slant in-bounds (+6 yds, clock running)",
                passSlant.YardsGained == 6 && !passSlant.ClockStopped && passSlant.SecondsUsed == 6);

            // --- 3. RUN PLAY ---
            Section("3. RUN PLAY");

            StartTest("Run: Fumble turnover");
            SetRng(typeof(RunPlay), 2);
            var runFumble = new RunPlay(home).ExecutePlay("Prevent Pass Coverage");
            Verify("Run: Fumble turnover",
                runFumble.Turnover && runFumble.ClockStopped);

            StartTest("Run (Blitz): Stuffed for -2 yds");
            SetRng(typeof(RunPlay), 50, -2, 6);
            var runStuffed = new RunPlay(home).ExecutePlay("All-Out Blitz");
            Verify("Run (Blitz): Stuffed for -2 yds",
                runStuffed.YardsGained == -2 && runStuffed.SecondsUsed == 6 && !runStuffed.ClockStopped);

            StartTest("Run (Prevent): Breakaway Touchdown");
            SetRng(typeof(RunPlay), 95);
            var runTd = new RunPlay(home).ExecutePlay("Prevent Pass Coverage");
            Verify("Run (Prevent): Breakaway Touchdown",
                runTd.TouchdownScored && runTd.ClockStopped);

            StartTest("Run (Prevent): Standard +8 yd gain in-bounds");
            SetRng(typeof(RunPlay), 50, 8, 7);
            var runGain = new RunPlay(home).ExecutePlay("Prevent Pass Coverage");
            Verify("Run (Prevent): Standard +8 yd gain in-bounds",
                runGain.YardsGained == 8 && runGain.SecondsUsed == 7 && !runGain.ClockStopped);

            // --- 4. FIELD GOAL PLAY (MAKES & DOINKS) ---
            Section("4. FIELD GOAL PLAY (MAKES & DOINKS)");

            StartTest("FG Make: Straight down the middle");
            SetRng(typeof(FieldGoalPlay), 50, 8);
            var fgStraight = new FieldGoalPlay(20, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Make: Straight down the middle",
                fgStraight.FieldGoalGood && fgStraight.Description.Contains("Straight"));

            StartTest("FG Make: Left upright doink IN");
            SetRng(typeof(FieldGoalPlay), 50, 1);
            var fgLeftDoink = new FieldGoalPlay(20, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Make: Left upright doink IN",
                fgLeftDoink.FieldGoalGood && fgLeftDoink.Description.Contains("left upright"));

            StartTest("FG Make: Right upright doink IN");
            SetRng(typeof(FieldGoalPlay), 50, 2);
            var fgRightDoink = new FieldGoalPlay(20, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Make: Right upright doink IN",
                fgRightDoink.FieldGoalGood && fgRightDoink.Description.Contains("right upright"));

            StartTest("FG Make: Crossbar bounce OVER");
            SetRng(typeof(FieldGoalPlay), 50, 3);
            var fgCrossbar = new FieldGoalPlay(20, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Make: Crossbar bounce OVER",
                fgCrossbar.FieldGoalGood && fgCrossbar.Description.Contains("crossbar"));

            // --- 5. FIELD GOAL PLAY (MISSES) ---
            Section("5. FIELD GOAL PLAY (MISSES)");

            StartTest("FG Miss: Wide left");
            SetRng(typeof(FieldGoalPlay), 95, 1);
            var fgWideLeft = new FieldGoalPlay(26, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Miss: Wide left",
                !fgWideLeft.FieldGoalGood && fgWideLeft.Turnover && fgWideLeft.Description.Contains("wide left"));

            StartTest("FG Miss: Wide right");
            SetRng(typeof(FieldGoalPlay), 95, 2);
            var fgWideRight = new FieldGoalPlay(26, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Miss: Wide right",
                !fgWideRight.FieldGoalGood && fgWideRight.Turnover && fgWideRight.Description.Contains("wide right"));

            StartTest("FG Miss: Upright doink OUT");
            SetRng(typeof(FieldGoalPlay), 95, 3);
            var fgDoinkOut = new FieldGoalPlay(26, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Miss: Upright doink OUT",
                !fgDoinkOut.FieldGoalGood && fgDoinkOut.Turnover && fgDoinkOut.Description.Contains("bounces out"));

            StartTest("FG Miss: Blocked at the line");
            SetRng(typeof(FieldGoalPlay), 95, 4);
            var fgBlocked = new FieldGoalPlay(26, home).ExecutePlay("Prevent Pass Coverage");
            Verify("FG Miss: Blocked at the line",
                !fgBlocked.FieldGoalGood && fgBlocked.Turnover && fgBlocked.Description.Contains("BLOCKED"));

            // --- 6. KICKOFF RETURN DRAMA ---
            Section("6. KICKOFF RETURN DRAMA");

            StartTest("Kickoff Drama: 97-yard return TD gives away team the win");
            var kickoffDriveLoss = new DriveManager(home, away) { HomeScore = 27, TimeRemaining = 10 };
            SetRng(typeof(Program), 5);
            InvokeKickoffDrama(kickoffDriveLoss);
            Verify("Kickoff Drama: 97-yard return TD gives away team the win",
                kickoffDriveLoss.AwayScore == 32 && kickoffDriveLoss.TimeRemaining == 0);

            StartTest("Kickoff Drama: Special teams tackle preserves home win");
            var kickoffDriveWin = new DriveManager(home, away) { HomeScore = 27, TimeRemaining = 10 };
            SetRng(typeof(Program), 50, 10);
            InvokeKickoffDrama(kickoffDriveWin);
            Verify("Kickoff Drama: Special teams tackle preserves home win",
                kickoffDriveWin.AwayScore == 26 && kickoffDriveWin.GameEnded);

            // --- 7. DRIVE MANAGER RULES ---
            Section("7. DRIVE MANAGER RULES");

            StartTest("DriveManager: 1st down conversion & clock math (2nd & 4 -> 1st & 10)");
            var drive1 = new DriveManager(home, away);
            drive1.ApplyPlayResult(new PlayResult(5, 6, false, "5-yard gain"));
            Verify("DriveManager: 1st down conversion & clock math (2nd & 4 -> 1st & 10)",
                drive1.CurrentDown == 1 && drive1.YardLine == 21 && drive1.YardsToGo == 10 && drive1.TimeRemaining == 18);

            StartTest("DriveManager: Reaching 0-yard line awards TD & ends game");
            drive1.ApplyPlayResult(new PlayResult(21, 5, false, "21-yard gain"));
            Verify("DriveManager: Reaching 0-yard line awards TD & ends game",
                drive1.ScoredTouchdown && drive1.HomeScore == 30 && drive1.GameEnded);

            StartTest("DriveManager: 1st timeout succeeds, 2nd fails");
            var drive2 = new DriveManager(home, away);
            bool firstTimeout = drive2.UseTimeout();
            bool secondTimeout = drive2.UseTimeout();
            Verify("DriveManager: 1st timeout succeeds, 2nd fails",
                firstTimeout && !secondTimeout);

            StartTest("DriveManager: Spiking on 4th down causes turnover on downs");
            drive2.SpikeBall();
            drive2.SpikeBall();
            drive2.SpikeBall();
            Verify("DriveManager: Spiking on 4th down causes turnover on downs",
                drive2.GameEnded && drive2.TimeRemaining == 3);

            // --- 8. REAL-TIME CLOCK & CUSTOM YARDAGE ---
            Section("8. REAL-TIME CLOCK & CUSTOM YARDAGE");

            StartTest("DriveManager: TimeoutsLeft tracks remaining timeouts");
            var customClockDrive = new DriveManager(home, away);
            bool initialTimeoutOk = customClockDrive.TimeoutsLeft == 1;
            customClockDrive.UseTimeout("Test Timeout");
            bool usedTimeoutOk = customClockDrive.TimeoutsLeft == 0;
            Verify("DriveManager: TimeoutsLeft tracks remaining timeouts",
                initialTimeoutOk && usedTimeoutOk);

            StartTest("RunPlay: Uses actual remaining yardLine (12 yds) on touchdowns");
            SetRng(typeof(RunPlay), 95);
            var shortFieldRun = new RunPlay(home, 12).ExecutePlay("Prevent Pass Coverage");
            Verify("RunPlay: Uses actual remaining yardLine (12 yds) on touchdowns",
                shortFieldRun.TouchdownScored && shortFieldRun.YardsGained == 12);

            StartTest("DriveManager: SpikeBall(2) deducts custom seconds & advances down");
            customClockDrive.SpikeBall(2);
            Verify("DriveManager: SpikeBall(2) deducts custom seconds & advances down",
                customClockDrive.TimeRemaining == 22 && customClockDrive.CurrentDown == 3);

            StartTest("PassPlay: Uses actual remaining yardLine (12 yds) on touchdowns");
            SetRng(typeof(PassPlay), 50);
            var shortFieldPass = new PassPlay(home, 12).ExecutePlay("All-Out Blitz");
            Verify("PassPlay: Uses actual remaining yardLine (12 yds) on touchdowns",
                shortFieldPass.TouchdownScored && shortFieldPass.YardsGained == 12);

            Console.WriteLine("\n==================================================================");
            Console.WriteLine($" TEST SUMMARY: {_passed} Passed | {_failed} Failed");
            Console.WriteLine("==================================================================");
        }

        private static void Section(string title) {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine($"  {title}");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
        }

        private static void StartTest(string testName) {
            _testNumber++;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n--- [TEST #{_testNumber}/29] {testName} ---");
            Console.ResetColor();
        }

        private static void SetRng(Type targetType, params int[] rolls) {
            FieldInfo? field = targetType.GetField("_rng", BindingFlags.NonPublic | BindingFlags.Static);
            if (field == null) {
                throw new InvalidOperationException($"Could not find static _rng field on {targetType.Name}.");
            }
            field.SetValue(null, new TestRandom(rolls));
        }

        private static void InvokeKickoffDrama(DriveManager drive) {
            MethodInfo? method = typeof(Program).GetMethod("RunKickoffReturnDrama", BindingFlags.NonPublic | BindingFlags.Static);
            if (method == null) {
                throw new InvalidOperationException("Could not find RunKickoffReturnDrama on Program.");
            }
            method.Invoke(null, new object[] { drive });
        }

        private static void Verify(string testName, bool condition) {
            if (condition) {
                _passed++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[PASS] {testName}");
            } else {
                _failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[FAIL] {testName}");
            }
            Console.ResetColor();
        }
    }
}