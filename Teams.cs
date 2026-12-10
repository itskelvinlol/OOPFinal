using System.Collections.Generic;

namespace OOPFinal {
    public class Team {
        public string City { get; }
        public string Name { get; }
        public string Abbreviation { get; }
        public string QB { get; }
        public string RB { get; }
        public string WR1 { get; }
        public string WR2 { get; }
        public string TE { get; }
        public string Kicker { get; }
        public string FullName => $"{City} {Name}";

        public Team(string city, string name, string abbreviation, string qb, string rb, string wr1, string wr2, string te, string kicker) {
            City = city;
            Name = name;
            Abbreviation = abbreviation;
            QB = qb;
            RB = rb;
            WR1 = wr1;
            WR2 = wr2;
            TE = te;
            Kicker = kicker;
        }

        public static List<Team> GetAllTeams() => new List<Team> {
            new Team("Minnesota", "Vikings", "MIN", "Kirk Cousins", "Aaron Jones", "Justin Jefferson", "Jordan Addison", "TJ Hockenson", "Will Reichard")
            
        };
    }
}