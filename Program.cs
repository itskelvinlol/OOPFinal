using System;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;

namespace OOPFinal {
    internal class Program {
        private static Random _rng = new Random();
        public static void Main(string[] args) {
            List<Team> allTeams = Team.GetAllTeams();

            while (true) {
                Team homeTeam = SelectHomeTeam(allTeams);

                List<Team> awayCandidates = allTeams.FindAll(t => t.Abbreviation != homeTeam.Abbreviation);
                Team awayTeam = awayCandidates[_rng.Next(awayCandidates.Count)];


                Msg($"MATCHUP: {awayTeam.Name} @ {homeTeam.Name}");
                Msg($"24 seconds left, {awayTeam.Name} lead 26-24, the ball is on the 26-yard line. 1 timeout remaining.");
                Msg("What's your call, coach?");


                // The user prompts 1, 2, or 3 for their choice.

                DriveManager drive = new DriveManager(homeTeam, awayTeam);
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

                    if (choice.Equals("testkit", StringComparison.OrdinalIgnoreCase)) {
                        TestKit.RunAllTests();
                        Msg("\nPress any key to exit.");
                        Console.ReadKey();
                        return;
                    }
                    if (choice == "1") { // Handle Inside/Outside Zone Run
                        selectedPlay = new RunPlay(homeTeam, drive.YardLine);
                    } else if (choice == "2") { // Handle Play Action Pass
                        selectedPlay = new PassPlay(homeTeam, drive.YardLine);
                    } else if (choice == "3") { // Handle Field Goal
                        selectedPlay = new FieldGoalPlay(drive.YardLine, homeTeam);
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
                        Msg($"\n[ALERT] Clock is RUNNING! The {awayTeam.Name} are slow to unpile!\n");

                        if (drive.TimeoutsLeft > 0) {
                            Msg("1. [TIMEOUT] Call your FINAL TIMEOUT (Stops clock immediately)", ConsoleColor.Green);
                        } else {
                            Msg("1. [NO TIMEOUTS REMAINING]", ConsoleColor.Red);
                        }

                        if (drive.CurrentDown == 4) {
                            Msg("2. [SPIKE] IT'S FOURTH DOWN, THIS WILL RESULT IN TURNOVER ON DOWNS.", ConsoleColor.Red);
                        } else {
                            Msg("2. [SPIKE] Hurry up to the line and spike the ball (Costs 2s snap + reaction time)", ConsoleColor.Yellow);
                        }


                        Msg("3. [NO HUDDLE] Hustle to line up and run the next play (Costs reaction time only)\n", ConsoleColor.Red);

                        string reaction = WaitForClockReaction(drive);

                        if (reaction == "EXPIRED") {
                            Msg($"\n>> The clock runs out before {homeTeam.City} can get another play off!", ConsoleColor.Red);
                            drive.GameEnded = true;
                        } else if (reaction == "1") {
                            if (!drive.UseTimeout("Avoid Clock Runoff")) {
                                if (drive.CurrentDown == 4) {
                                    Msg($"No timeouts left! On 4th down, {homeTeam.QB} waves off the spike and calls an emergency pass at the line!", ConsoleColor.Yellow);
                                    drive.TimeRemaining -= 2; // Brief scramble to get set before the snap

                                    if (drive.TimeRemaining > 0) {
                                        string emergencyCoverage = (_rng.Next(1, 101) <= 50) ? "All-Out Blitz" : "Prevent Pass Coverage";
                                        Play emergencyPass = new PassPlay(homeTeam, drive.YardLine);
                                        PlayResult emergencyResult = emergencyPass.ExecutePlay(emergencyCoverage);
                                        drive.ApplyPlayResult(emergencyResult);
                                    }
                                } else if (drive.TimeRemaining <= 5) {
                                    Msg($"No timeouts left! Confusion erupts at the line—{homeTeam.QB} frantically signals for a timeout, realizes too late, and the clock hits 0:00 before he can spike it!", ConsoleColor.Red);
                                    drive.TimeRemaining = 0;
                                    drive.GameEnded = true;
                                } else {
                                    Msg($"No timeouts left! {homeTeam.QB} is screaming at you from the field after spiking the ball!", ConsoleColor.Red);
                                    drive.SpikeBall(5);
                                }
                            }
                        } else if (reaction == "2") {
                            drive.SpikeBall(2);
                        } else {
                            Msg($"{homeTeam.City} hurries to the line of scrimmage!", ConsoleColor.Red);
                        }

                        if (!drive.GameEnded && drive.TimeRemaining <= 0) {
                            Msg($"\n>> The clock runs out before {homeTeam.City} can snap the ball!", ConsoleColor.Red);
                            drive.GameEnded = true;
                        }
                    }
                }

                // Dramatic Finale:

                if (earlyFieldGoal && drive.HomeScore > drive.AwayScore && drive.TimeRemaining > 0) {
                    RunKickoffReturnDrama(drive);
                }

                Console.WriteLine("\n==================================================================");
                Console.WriteLine("                         FINAL SCORE                              ");
                Console.WriteLine($"             {drive.HomeTeam.Name}: {drive.HomeScore}  |  {drive.AwayTeam.Name}: {drive.AwayScore}");
                Console.WriteLine("==================================================================");

                if (drive.HomeScore > drive.AwayScore) {
                    Msg($"VICTORY! The {homeTeam.Name} pull off the dramatic red-zone comeback!");
                } else {
                    Msg($"DEFEAT. The {homeTeam.Name} fall short in the final seconds.");
                }

                string playAgain;
                while (true) {
                    Console.Write("Play again? (y/n): ");
                    playAgain = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();
                    if (playAgain == "Y" || playAgain == "N") {
                        break;
                    }
                    Msg("Invalid selection. Please enter 'Y' or 'N'.");
                }

                if (playAgain == "N") {
                    break;
                }
                Console.WriteLine();
            }

            Msg("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Simulates the dramatic return if you leave seconds on the clock after a field goal
        private static void RunKickoffReturnDrama(DriveManager drive) {
            Msg("\n==================================================================");
            Msg($"[KICKOFF DRAMA] {drive.HomeTeam.Name} lead {drive.HomeScore}-{drive.AwayScore}, but there are {drive.TimeRemaining} seconds left on the clock!");
            Msg($"{drive.HomeTeam.City} must kick off to the {drive.AwayTeam.City} with the game on the line!");
            Msg("==================================================================");
            Thread.Sleep(2000);
            broadcastMsg($"\n{drive.HomeTeam.Kicker} tees up the ball at the 35-yard line...", 1500);
            broadcastMsg($"Whistle blows... {drive.HomeTeam.Kicker} approaches and boots a high kickoff...", 1600);
            broadcastMsg("Fielded by the return man at his own 3-yard line!", 1500);
            broadcastMsg("He follows a wall of blockers across the 15... cuts across the 25...", 1600);
            broadcastMsg("HE SHEDS ONE TACKLE AT THE 35! HE'S IN THE OPEN FIELD!", 1800);
            dramaticPause();
            Console.WriteLine();

            // 8% chance the opponent returns it all the way to the house
            int returnRoll = _rng.Next(1, 101);

            if (returnRoll <= 8) {
                broadcastMsg($"OH NO! HE BREAKS OUTSIDE! ONLY {drive.HomeTeam.Kicker} LEFT TO BEAT!", 1600);
                broadcastMsg($"HE HURDLES THE KICKER! 20... 10... 5... TOUCHDOWN {drive.AwayTeam.Name.ToUpper()}!", 1800);
                broadcastMsg("A 97-YARD WALK-OFF KICKOFF RETURN AS TIME EXPIRES! ABSOLUTE DISASTER!", 1500);
                broadcastMsg2("Un", 1700);
                Console.Write("believable!");
                Thread.Sleep(1000);
                Console.WriteLine();


                drive.AwayScore += 6;
                drive.TimeRemaining = 0;
            } else {
                broadcastMsg($"Here comes the {drive.HomeTeam.Name} coverage unit! {drive.HomeTeam.Kicker} slows him down...", 1400);
                broadcastMsg("AND HE IS LEVELLED AT THE 48-YARD LINE BY SPECIAL TEAMS!", 1400);
                broadcastMsg($"TRIPLE ZEROES HIT THE CLOCK! THE {drive.HomeTeam.Name.ToUpper()} PREVAIL!", 1400);
                drive.TimeRemaining = 0;
            }
        }


        public static void Msg(string message) {
            Console.WriteLine(message);
        }
        public static void Msg(string message, ConsoleColor color) {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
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

        public static void dramaticPause(int delay = 700) {
            for (int i = 0; i < 3; i++) {
                Console.Write(".");
                Thread.Sleep(delay);
            }
        }

        private static Team SelectHomeTeam(List<Team> teams) {
            Console.WriteLine("==================================================================");
            Console.WriteLine("                       SELECT YOUR HOME TEAM                      ");
            Console.WriteLine("==================================================================");

            int half = teams.Count / 2;
            for (int i = 0; i < half; i++) {
                string left = $"{i + 1,2}. {teams[i].FullName,-24}";
                string right = $"{i + 1 + half,2}. {teams[i + half].FullName}";
                Console.WriteLine($"  {left}   {right}");
            }
            Console.WriteLine("==================================================================");

            while (true) {
                Console.Write($"Enter team number (1-{teams.Count}): ");
                if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= teams.Count) {
                    return teams[choice - 1];
                }
                Msg($"Invalid selection. Please enter a number between 1 and {teams.Count}.");
            }
        }

        private static string WaitForClockReaction(DriveManager drive) {
            Stopwatch timer = Stopwatch.StartNew();
            int lastSecond = 0;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"\r[CLOCK RUNNING: 0:{drive.TimeRemaining:D2}] Press 1, 2, or 3 now: ");

            while (drive.TimeRemaining > 0) {
                if (Console.KeyAvailable) {
                    char key = Console.ReadKey(intercept: true).KeyChar;
                    if (key == '1' || key == '2' || key == '3') {
                        Console.WriteLine(key);
                        Console.ResetColor();
                        return key.ToString();
                    }
                }

                int elapsedSeconds = (int)timer.Elapsed.TotalSeconds;
                if (elapsedSeconds > lastSecond) {
                    int diff = elapsedSeconds - lastSecond;
                    lastSecond = elapsedSeconds;
                    drive.TimeRemaining -= diff;

                    if (drive.TimeRemaining <= 0) {
                        Console.WriteLine("\r[CLOCK RUNNING: 0:00] TIME EXPIRED!");
                        Console.ResetColor();
                        return "EXPIRED";
                    }
                    Console.Write($"\r[CLOCK RUNNING: 0:{drive.TimeRemaining:D2}] Press 1, 2, or 3 now: ");
                }
                Thread.Sleep(50);
            }
            Console.ResetColor();
            return "EXPIRED";
        }
    }
}