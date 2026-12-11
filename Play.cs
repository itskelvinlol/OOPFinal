using System;
using System.Threading;

namespace OOPFinal {
    public abstract class Play {

        public string PlayName { get; protected set; }
        protected Team Offense { get; }

        public Play(string playName, Team offense) {
            PlayName = playName;
            Offense = offense;
        }

        // broadcastMsg prints the message with a line break before it.
        protected void broadcastMsg(string msg, int delay = 1300) {
            Console.WriteLine($"\n[Broadcast] {msg}");
            Thread.Sleep(delay);
        }
        
        // broadcastMsg2 is similar to broadcastMsg but without the line break.
        protected void broadcastMsg2(string msg, int delay = 300) {
            Console.Write($"[Broadcast] {msg}");
            Thread.Sleep(delay);
        }

        protected void dramaticPause(int delay = 300) {
            for (int i = 0; i < 3; i++) {
                Console.Write(".");
                Thread.Sleep(delay);
            }
        }

        public abstract PlayResult ExecutePlay(string defensiveCoverage);
    }
}
