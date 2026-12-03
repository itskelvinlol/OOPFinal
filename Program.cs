using System;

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

                Msg("Choose your playcall:");
                Msg("1. Inside/Outside Zone Run");
                Msg("2. Play Action Pass");
                Msg("3. Field Goal");
                Console.Write("Enter selection (1-3): ");

                string choice = Console.ReadLine() ?? string.Empty;
                Play selectedPlay = null;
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

                
            }
        }

        public static void Msg(string message) {
            Console.WriteLine(message);
        }
    }
}