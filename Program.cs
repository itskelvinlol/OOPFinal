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
            Msg($"The {drive.HomeTeam.Name} must kick off to the {drive.AwayTeam.Name} with the game on the line!");
            Msg("==================================================================");
            Thread.Sleep(2000);
            broadcastMsg($"{drive.HomeTeam.Kicker} tees up the ball at the 35-yard line...", 1500);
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
                drive.GameEnded = true;
            } else {
                broadcastMsg($"The {drive.HomeTeam.Name} gunners take a great pursuit angle from behind...", 1400);
                broadcastMsg("AND THEY TRACK HIM DOWN AND LEVEL HIM AT THE 48-YARD LINE!", 1400);

                int returnSeconds = Math.Min(drive.TimeRemaining, 5);
                drive.TimeRemaining -= returnSeconds;

                if (drive.TimeRemaining <= 0) {
                    broadcastMsg($"TRIPLE ZEROES HIT THE CLOCK! THE {drive.HomeTeam.Name.ToUpper()} PREVAIL!", 1400);
                    drive.TimeRemaining = 0;
                    drive.GameEnded = true;
                } else {
                    broadcastMsg($"Clock stops on the change of possession with 0:{drive.TimeRemaining:D2} left!", 1400);
                    WatchDefensiveStand(drive, 52); // Tackled at their own 48-yard line (52 yds to end zone)
                    drive.GameEnded = false;
                }
            }
        }

        private static void WatchDefensiveStand(DriveManager drive, int yardsToEndZone = 52) {
            drive.GameEnded = false;
            int down = 1;

            Msg($"\n--- SIDELINE VIEW: {drive.HomeTeam.Name.ToUpper()} DEFENSE TAKES THE FIELD ---", ConsoleColor.Cyan);
            Thread.Sleep(1500);

            while (drive.TimeRemaining > 0 && !drive.GameEnded) {
                string downLabel = down == 1 ? "1st" : down == 2 ? "2nd" : down == 3 ? "3rd" : "4th";
                string fieldPos = yardsToEndZone > 50
                    ? $"Own {100 - yardsToEndZone}"
                    : $"{drive.HomeTeam.Abbreviation} {yardsToEndZone}";
                int clockBeforePlay = drive.TimeRemaining;

                // Opponent attempts a last-second game-winning FG if inside the 35-yd line with 5s or less
                if (yardsToEndZone <= 35 && drive.TimeRemaining <= 5) {
                    int kickDist = yardsToEndZone + 17;
                    Console.Write($"\n[0:{clockBeforePlay:D2}] {downLabel} Down ({fieldPos}) — {kickDist}-yd game-winning FG attempt... ");
                    Thread.Sleep(2200);
                    dramaticPause();

                    drive.TimeRemaining = 0;

                    if (_rng.Next(1, 101) <= 55) {
                        Msg("IT'S GOOD! Heartbreak on the sideline!", ConsoleColor.Red);
                        drive.AwayScore += 3;
                    } else {
                        Msg($"NO GOOD! WIDE RIGHT! {drive.HomeTeam.Name.ToUpper()} SURVIVE!", ConsoleColor.Green);
                    }
                    drive.GameEnded = true;
                    return;
                }

                // 4th down desperation throws carry higher interception & incompletion odds
                int intChance = (down == 4) ? 30 : 15;
                int sackChance = (down == 4) ? 50 : 40;
                int incChance = (down == 4) ? 88 : 75;

                int roll = _rng.Next(1, 101);
                int playSeconds = Math.Min(drive.TimeRemaining, 5);
                drive.TimeRemaining -= playSeconds;

                if (roll <= intChance) {
                    Console.Write($"\n[0:{clockBeforePlay:D2}] {downLabel} Down ({fieldPos}) — {drive.AwayTeam.QB} heaves it downfield... ");
                    Thread.Sleep(2000);
                    dramaticPause();
                    Msg($"INTERCEPTED BY THE {drive.HomeTeam.Name.ToUpper()}! GAME OVER!", ConsoleColor.Green);
                    drive.GameEnded = true;
                } else if (roll <= sackChance) {
                    Console.Write($"\n[0:{clockBeforePlay:D2}] {downLabel} Down ({fieldPos}) — {drive.AwayTeam.QB} drops back to pass... ");
                    Thread.Sleep(1800);

                    int extraRunoff = Math.Min(drive.TimeRemaining, 3);
                    drive.TimeRemaining -= extraRunoff;
                    yardsToEndZone = Math.Min(99, yardsToEndZone + 7);
                    down++;
                    Msg($"SACKED! (-7 yds, clock runs to 0:{drive.TimeRemaining:D2})", ConsoleColor.Green);
                } else if (roll <= incChance) {
                    Console.Write($"\n[0:{clockBeforePlay:D2}] {downLabel} Down ({fieldPos}) — {drive.AwayTeam.QB} fires toward the sideline... ");
                    Thread.Sleep(1800);

                    down++;
                    Msg($"INCOMPLETE! (Clock stops at 0:{drive.TimeRemaining:D2})", ConsoleColor.Yellow);
                } else {
                    Console.Write($"\n[0:{clockBeforePlay:D2}] {downLabel} Down ({fieldPos}) — {drive.AwayTeam.QB} hits a receiver in stride... ");
                    Thread.Sleep(1800);

                    int gain = _rng.Next(18, 36);
                    yardsToEndZone -= gain;

                    if (yardsToEndZone <= 0) {
                        dramaticPause();
                        Msg($"BREAKS FREE FOR A WALK-OFF TOUCHDOWN! {drive.AwayTeam.Name.ToUpper()} WIN!", ConsoleColor.Red);
                        drive.AwayScore += 6;
                        drive.GameEnded = true;
                        return;
                    }

                    down = 1; // 18+ yard gain moves the chains
                    Msg($"CAUGHT for +{gain} yds! (1st Down at {drive.HomeTeam.Abbreviation} {yardsToEndZone})", ConsoleColor.Red);
                }

                Thread.Sleep(1200);

                if (!drive.GameEnded && down > 4) {
                    Msg($"\nTURNOVER ON DOWNS! THE {drive.HomeTeam.Name.ToUpper()} DEFENSE HOLDS!", ConsoleColor.Green);
                    drive.GameEnded = true;
                } else if (!drive.GameEnded && drive.TimeRemaining <= 0) {
                    Msg($"\nTRIPLE ZEROES! THE {drive.HomeTeam.Name.ToUpper()} PREVAIL!", ConsoleColor.Green);
                    drive.GameEnded = true;
                }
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