using System;
using System.Threading;

namespace OOPFinal {
    internal class Program {
        private static Random _rng = new Random();
        public static void Main(string[] args) {
            Msg("Okay coach, let's get started.");
            Msg("24 seconds left, 26-24, ball is on the 26-yard line. 1 timeout remaining.");
            Msg("What's your call, coach?");


            // The user prompts 1, 2, or 3 for their choice.

            DriveManager drive = new DriveManager();
            bool earlyFieldGoal = false;

            while (!drive.GameEnded) {
                drive.displayScoreboard();

                string defensiveCoverage = (_rng.Next(1, 101) <= 50) ? "All-Out Blitz" : "Prevent Pass Coverage";
                Msg($"[PRE-SNAP READ] Defense shows: *** {defensiveCoverage.ToUpper()} ***");

                Msg("Choose your playcall:");
                Msg("1. Inside/Outside Zone Run");
                Msg("2. Play Action Pass");
                Msg("3. Field Goal");
                Console.Write("Enter selection (1-3): ");

                string choice = Console.ReadLine() ?? string.Empty;
                Play? selectedPlay = null;
                if (choice == "1") { // Handle Inside/Outside Zone Run
                    selectedPlay = new RunPlay();
                } else if (choice == "2") { // Handle Play Action Pass
                    selectedPlay = new PassPlay();
                } else if (choice == "3") { // Handle Field Goal
                    selectedPlay = new FieldGoalPlay(drive.YardLine);
                    earlyFieldGoal = true;
                } else {
                    Msg("Invalid selection. Enter 1, 2, or 3.\n");
                    continue;
                }

                // Execute the selected play
                PlayResult result = selectedPlay.ExecutePlay(defensiveCoverage);
                drive.ApplyPlayResult(result);
            
                // In-bounds Clock Management
                if (!result.ClockStopped && !drive.GameEnded && drive.TimeRemaining > 0) {
                    Msg("\n[ALERT] Clock is RUNNING! Defenders are slow to unpile!");
                    Msg("What do you want to do?");
                    Msg("1. Call your FINAL TIMEOUT (Stops clock immediately)");
                    Msg("2. Hurry up to the line and spike the ball (Costs 7 seconds)");
                    Msg("3. Hustle to line up and run the next play without a spike (Costs 10 seconds)");
                    Console.Write("Enter reaction (1-3): ");

                    string reaction = Console.ReadLine() ?? string.Empty;


                    if (reaction == "1") {
                        if (!drive.UseTimeout("Avoid 10-Second Clock Runoff")) {
                            Msg("No timeouts! Offense has to rush to the line (-10 seconds).");
                            drive.TimeRemaining -= 10;
                        }
                    }
                    else if (reaction == "2") {
                        Msg("QB spikes the ball! Clock stopped, but costs 7 seconds and burns a down.");
                        drive.SpikeBall();
                    }
                    else {
                        Msg("Offense scrambles to the line of scrimmage (-10 seconds).");
                        drive.TimeRemaining -= 10;
                    }

                    if (drive.TimeRemaining <= 0) {
                        Msg("\n>> The clock runs out before the offense can snap the ball!");
                        drive.GameEnded = true;
                    }
                }
            }

            // Dramatic Finale:

            if (earlyFieldGoal && drive.VikingsScore > drive.OpponentScore && drive.TimeRemaining > 0) {
                RunKickoffReturnDrama(drive);
            }

            Console.WriteLine("\n==================================================================");
            Console.WriteLine("                         FINAL SCORE                              ");
            Console.WriteLine($"             Vikings: {drive.VikingsScore}  |  Opponent: {drive.OpponentScore}");
            Console.WriteLine("==================================================================");

            if (drive.VikingsScore > drive.OpponentScore) {
                Msg("VICTORY! The Vikings pull off the dramatic red-zone comeback!");
            } else {
                Msg("DEFEAT. The Vikings fall short in the final seconds.");
            }

            Msg("\nPress any key to exit...");
            Console.ReadKey();
        }

    // Simulates the dramatic return if you leave seconds on the clock after a field goal
        private static void RunKickoffReturnDrama(DriveManager drive) {
            Msg("\n==================================================================");
            Msg($"[KICKOFF DRAMA] Vikings lead {drive.VikingsScore}-{drive.OpponentScore}, but there are {drive.TimeRemaining} seconds left on the clock!");
            Msg("Minnesota must kick off to the opponent with the game on the line!");
            Msg("==================================================================");
            Thread.Sleep(2000);
            broadcastMsg("\nReichard tees up the ball at the 35-yard line...", 1500);
            broadcastMsg("Whistle blows... Reichard approaches and boots a high kickoff...", 1600);
            broadcastMsg("Fielded by the return man at his own 3-yard line!", 1500);
            broadcastMsg("He follows a wall of blockers across the 15... cuts across the 25...", 1600);
            broadcastMsg("HE SHEDS ONE TACKLE AT THE 35! HE'S IN THE OPEN FIELD!", 1800);
            dramaticPause();
            Console.WriteLine();

            // 8% chance the opponent returns it all the way to the house
            int returnRoll = _rng.Next(1, 101);

            if (returnRoll <= 8) {
                broadcastMsg("OH NO! HE BREAKS OUTSIDE! ONLY REICHARD LEFT TO BEAT!", 1600);
                broadcastMsg("HE HURDLES THE KICKER! 20... 10... 5... TOUCHDOWN OPPONENT!", 1800);
                broadcastMsg("A 97-YARD WALK-OFF KICKOFF RETURN AS TIME EXPIRES! ABSOLUTE DISASTER!", 1500);
                broadcastMsg2("Un", 1700);
                broadcastMsg2("believable!", 1000);


                drive.OpponentScore += 6;
                drive.TimeRemaining = 0;
            } else {
                broadcastMsg("Here comes the Vikings coverage unit! Reichard slows him down...", 1400);
                broadcastMsg("AND HE IS LEVELLED AT THE 48-YARD LINE BY SPECIAL TEAMS!", 1400);
                broadcastMsg("TRIPLE ZEROES HIT THE CLOCK! THE VIKINGS PREVAIL!", 1400);
                drive.TimeRemaining = 0;
            }
        }
    

        public static void Msg(string message) {
            Console.WriteLine(message);
        }

        public static void broadcastMsg(string msg, int delay = 1300) {
            Msg($"\n[Broadcast] {msg}");
            Thread.Sleep(delay);
        }
        
        // broadcastMsg2 is similar to broadcastMsg but without the line break.
        public static void broadcastMsg2(string msg, int delay = 300) {
            Console.Write($"[Broadcast] {msg}");
            Thread.Sleep(delay);
        }

        public static void dramaticPause(int delay = 300) {
            Console.Write(".", delay);
            Console.Write(".", delay);
            Console.Write(".", delay);
        }
    }
}